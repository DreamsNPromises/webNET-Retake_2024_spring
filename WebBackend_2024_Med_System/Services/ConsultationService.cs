using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Data.DBTables;
using WebBackend_2024_Med_System.Models.Consultation;
using WebBackend_2024_Med_System.Models.IcdDiagnosis;
using WebBackend_2024_Med_System.Models.Speciality;

namespace WebBackend_2024_Med_System.Services
{
    public interface IConsultationService
    {
        Task<ConsultationModel> GetConsultation(Guid id);
    }


    public class ConsultationService : IConsultationService
    {
        private readonly IMapper _mapper;
        private readonly ApplicationDBContext _dbContext;

        public ConsultationService(ApplicationDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<ConsultationModel> GetConsultation(Guid id)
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
    }
}
