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
        Task<Guid> CreateCommentAsync(Guid consultationId, CommentCreateModel model, string doctorEmail);
        Task EditCommentAsync(Guid commentId, InspectionCommentCreateModel model, string doctorEmail);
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
        private readonly IDoctorService _doctorService;

        public ConsultationService(ApplicationDBContext dbContext, IMapper mapper, IDictionaryService dictionaryService, IDoctorService doctorService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _dictionaryService = dictionaryService;
            _doctorService = doctorService;
        }

        public async Task<ConsultationModel> GetConsultationAsync(Guid id)
        {
            var consultation = await _dbContext.Consultations
                .Include(i => i.Speciality)
                .Include(i => i.Comments).ThenInclude(i => i.Author)
                .Include(i => i.Inspection)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (consultation == null)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Консультация с таким ID не найдена" } };
            };

            var commentsList = new List<CommentModel>();

            foreach (var comment in consultation.Comments)
            {
                commentsList.Add(_mapper.Map<CommentModel>(comment));
            }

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

        public async Task<Guid> CreateCommentAsync(Guid consultationId, CommentCreateModel model, string doctorEmail)
        {
            Comment? commentParent = await _dbContext.Comments.FirstOrDefaultAsync(i => i.Id == model.ParentId);
            var consultation = await _dbContext.Consultations.FirstOrDefaultAsync(i => i.Id == consultationId);

            //TODO Добавить поле для доктора, который добавляет комментарий
            //UPD Сделано
            var doctor = await _doctorService.GetDoctorByEmailAsync(doctorEmail);

            if (doctor == null)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Доктор не найден" } };
            }

            if (commentParent != null && doctor.Speciality != commentParent.Author.Speciality)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Вы не можете оставлять комментарий не для своей специальности" } };
            }

            var comment = new Comment
            {
                CreateTime = DateTime.UtcNow,
                Content = model.Content,
                Parent = commentParent,
                Consultation = consultation,
                Author = doctor
            };

            _dbContext.Comments.Add(comment);
            await _dbContext.SaveChangesAsync();

            return comment.Id;
        }

        public async Task EditCommentAsync(Guid commentId, InspectionCommentCreateModel model, string doctorEmail)
        {
            var comment = await _dbContext.Comments.FirstOrDefaultAsync(i => i.Id == commentId);

            if (comment == null)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Комментарий с таким ID не найден" } };
            }

            var doctor = await _doctorService.GetDoctorByEmailAsync(doctorEmail);

            if (doctor == null)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Доктор не найден" } };
            }

            if(comment.Author != doctor)
            {
                throw new Exception { Data = { [StatusCodes.Status403Forbidden.ToString()] = "Вы не являетесь автором комментария" } };
            }

            comment.Content = model.Content;
            comment.ModifiedDate = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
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

            if (page.HasValue && page <= 0 || size.HasValue && size <= 0)
            {
                throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Неправильные значения страницы или размера страницы" } };
            }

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
                    .Any(d => d.Type == DiagnosisType.Main && icdRootCodes.Contains(d.IcdDiagnosis.RootCode)));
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
