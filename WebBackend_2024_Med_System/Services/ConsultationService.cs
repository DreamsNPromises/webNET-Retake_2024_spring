using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Data.DBTables;
using WebBackend_2024_Med_System.Models;
using WebBackend_2024_Med_System.Models.Consultation;
using WebBackend_2024_Med_System.Models.Diagnose;
using WebBackend_2024_Med_System.Models.IcdDiagnosis;
using WebBackend_2024_Med_System.Models.Inspection;
using WebBackend_2024_Med_System.Models.Patient;
using WebBackend_2024_Med_System.Models.Speciality;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebBackend_2024_Med_System.Services
{
    public interface IConsultationService
    {
        Task<ConsultationModel> GetConsultationAsync(Guid id);
        Task<Guid> CreateCommentAsync(Guid consultationId, CommentCreateModel model);
        Task EditCommentAsync(Guid commentId, InspectionCommentCreateModel model);
        Task<InspectionPagedListModel> GetYourSpecialityInspectionsAsync(
            string doctorEmail,
            bool? grouped,
            List<int> icdRoots,
            int? page,
            int? size);
    }


    public class ConsultationService : IConsultationService
    {
        private readonly IMapper _mapper;
        private readonly ApplicationDBContext _dbContext;
        private readonly IDictionaryService _dictionaryService;

        public ConsultationService(ApplicationDBContext dbContext, IMapper mapper, IDictionaryService dictionaryService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _dictionaryService = dictionaryService;
        }

        public async Task<ConsultationModel> GetConsultationAsync(Guid id)
        {
            var consultation = await _dbContext.Consultations
                .Include(i => i.Speciality)
                .Include(i => i.Comments).ThenInclude(i => i.Author)
                .Include(i => i.Inspection)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (consultation == null) return null;

            var commentsList = new List<CommentModel>();

            foreach (var comment in consultation.Comments)
            {
                commentsList.Add(_mapper.Map<CommentModel>(comment));
            }

            Console.WriteLine(commentsList.Count());

            var consultationModel = new ConsultationModel
            {
                Id = consultation.Id,
                CreateTime = consultation.CreateTime,
                InspectionId = consultation.Inspection.Id,
                Speciality = _mapper.Map<SpecialityModel>(consultation.Speciality),
                Comments = commentsList
            };

            return consultationModel;
        }

        public async Task<Guid> CreateCommentAsync(Guid consultationId, CommentCreateModel model)
        {
            try
            {
                Comment? commentParent = await _dbContext.Comments.FirstOrDefaultAsync(i => i.Id == model.ParentId);
                var consultation = await _dbContext.Consultations.FirstOrDefaultAsync(i => i.Id == consultationId);

                //TODO Добавить поле для доктора, который добавляет комментарий

                var comment = new Comment
                {
                    CreateTime = DateTime.UtcNow,
                    Content = model.Content,
                    Parent = commentParent,
                    Consultation = consultation
                };

                _dbContext.Comments.Add(comment);
                await _dbContext.SaveChangesAsync();

                return comment.Id;
            }
            catch (Exception ex)
            {
                // Здесь можно добавить логирование исключения
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Повторное возбуждение исключения для передачи его вызывающему коду
            }
        }

        public async Task EditCommentAsync(Guid commentId, InspectionCommentCreateModel model)
        {
            try
            {
                var comment = await _dbContext.Comments.FirstOrDefaultAsync(i => i.Id == commentId);

                comment.Content = model.Content;
                comment.ModifiedDate = DateTime.UtcNow;

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Здесь можно добавить логирование исключения
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Повторное возбуждение исключения для передачи его вызывающему коду
            }
        }

        public async Task<InspectionPagedListModel> GetYourSpecialityInspectionsAsync(
            string doctorEmail,
            bool? grouped,
            List<int> icdRoots,
            int? page,
            int? size)
        {
            var specialityId = _dbContext.Doctors
                .FirstOrDefault(d => d.Email == doctorEmail).Speciality.Id;

            IQueryable<Inspection> query = _dbContext.Inspections
                .Include(i => i.Diagnoses).ThenInclude(d => d.IcdDiagnosis)
                .Include(i => i.Consultations)
                .Where(i => i.Consultations.Any(c => c.Speciality.Id == specialityId));

            if (grouped.Value == true)
            {
                query = query.Where(i => i.PreviousInspectionId == null);
            }

            if (icdRoots.Count != 0)
            {
                var icdRootCodes = _dictionaryService.GetIcdRootCodes(icdRoots.Distinct().ToList());

                query = query
                    .Where(i => i.Diagnoses
                    .Any(d => d.Type == DiagnosisType.MainEnum && icdRootCodes.Contains(d.IcdDiagnosis.RootCode)));
            }


            if (page.HasValue && size.HasValue)
            {
                query = query.Skip((page.Value - 1) * size.Value).Take(size.Value);
            }

            var inspections = await query.ToListAsync();

            var inspectionPreviewModels = _mapper.Map<List<InspectionPreviewModel>>(inspections);

            var responseModel = new InspectionPagedListModel
            {
                Inspections = inspectionPreviewModels,
                Pagination = new PageInfoModel
                {
                    Size = size ?? 0,
                    Count = inspectionPreviewModels.Count,
                    Current = page ?? 0
                }
            };

            return responseModel;
        }
    }
}
