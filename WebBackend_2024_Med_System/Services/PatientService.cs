using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Security.Claims;
using System.Xml.Linq;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Models.Diagnose;
using WebBackend_2024_Med_System.Models.Doctor;
using WebBackend_2024_Med_System.Models.Inspection;
using WebBackend_2024_Med_System.Models.Patient;

namespace WebBackend_2024_Med_System.Services
{
    public interface IPatientService
    {
        Task<PatientModel> CreatePatientAsync(PatientCreateModel model);
        Task<PatientPagedListModel> GetPatientsAsync(
            string? name,
            List<Conclusion>? conclusions,
            PatientSorting sorting,
            bool? scheduledVisits,
            bool? onlyMine,
            int? page,
            int? size,
            string doctorEmail);
        Task<InspectionModel> CreateInspectionAsync(Guid? patientId, InspectionCreateModel model);
        Task<InspectionPagedListModel> GetInspectionsAsync(
            Guid? patientId,
            bool? grouped,
            List<Guid?> icdRoots,
            int? page,
            int? size);
        Task<PatientModel> GetPatientCardAsync(Guid patientId);
        //Task<List<InspectionModel>> SearchInspectionsAsync(Guid patientId, InspectionSearchCriteriaModel criteria);
    }

    public class PatientService : IPatientService
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly IDoctorService _doctorService;

        public PatientService(ApplicationDBContext dbContext, IMapper mapper, IDoctorService doctorService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _doctorService = doctorService;
        }

        public async Task<PatientModel> CreatePatientAsync(PatientCreateModel model)
        {
            var patient = _mapper.Map<PatientModel>(model);
            patient.CreateTime = DateTime.UtcNow;

            _dbContext.Patients.Add(patient);
            await _dbContext.SaveChangesAsync();

            return _mapper.Map<PatientModel>(patient);
        }

        //TODO сделать фильтрацию при выборе списка пациентов
        public async Task<PatientPagedListModel> GetPatientsAsync(
            string? name,
            List<Conclusion>? conclusions,
            PatientSorting sorting,
            bool? scheduledVisits,
            bool? onlyMine,
            int? page,
            int? size,
            string doctorEmail)
        {
            IQueryable<PatientModel> query = _dbContext.Patients;

            // Применяем фильтры
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(p => p.Name.Contains(name));
            }

            if (conclusions != null && conclusions.Any())
            {
                query = query.Where(p => p.Inspections.Any(i => conclusions.Contains(i.Conclusion)));
            }

            if (scheduledVisits.HasValue)
            {
                if (scheduledVisits.Value)
                {
                    query = query.Where(p => p.Inspections.Any(i => i.NextVisitDate.HasValue && i.NextVisitDate > DateTime.UtcNow));
                }
                else
                {
                    query = query.Where(p => !p.Inspections.Any(i => i.NextVisitDate.HasValue && i.NextVisitDate > DateTime.UtcNow));
                }
            }

            var doctor = await _doctorService.GetDoctorByEmailAsync(doctorEmail);
            if (onlyMine.HasValue && onlyMine.Value && doctor != null)
            {
                query = query.Where(p => p.Inspections.Any(i => i.Doctor.Id == doctor.Id));
            }

            switch (sorting)
            {
                case PatientSorting.NameAscEnum:
                    query = query.OrderBy(p => p.Name);
                    break;
                case PatientSorting.NameDescEnum:
                    query = query.OrderByDescending(p => p.Name);
                    break;
                case PatientSorting.CreateAscEnum:
                    query = query.OrderBy(p => p.CreateTime);
                    break;
                case PatientSorting.CreateDescEnum:
                    query = query.OrderByDescending(p => p.CreateTime);
                    break;
                case PatientSorting.InspectionAscEnum:
                    query = query.OrderBy(p => p.Inspections.Min(i => i.Date));
                    break;
                case PatientSorting.InspectionDescEnum:
                    query = query.OrderByDescending(p => p.Inspections.Min(i => i.Date));
                    break;
            }

            if (page.HasValue && size.HasValue)
            {
                query = query.Skip((page.Value - 1) * size.Value).Take(size.Value);
            }

            var patients = await query.ToListAsync();

            var patientsCount = await query.CountAsync();

            PageInfoModel pagination = new PageInfoModel
            {
                Size = size ?? patientsCount,
                Count = patientsCount,
                Current = page ?? 1
            };

            PatientPagedListModel response = new PatientPagedListModel
            {
                Patients = patients,
                Pagination = pagination
            };

            return response;
        }

        public async Task<Guid?> CreateInspectionAsync(Guid? patientId, InspectionCreateModel model)
        {
            var patient = await _dbContext.Patients.FindAsync(patientId);

            if (patient == null) 
                return null;

            var inspection = _mapper.Map<InspectionModel>(model);
            inspection.Patient = patient;
            inspection.CreateTime = DateTime.UtcNow;

            //Вначале мы передаём код IcdDiagnosisId
            //Затем по нему заполняются поля в DiagnosisModel
            var diagnoses = new List<DiagnosisModel>();

            foreach (var diagnose in model.Diagnoses)
            {
                var diagnoseCreateModel = new DiagnosisCreateModel
                {
                    //CreateTime = DateTime.UtcNow,
                    IcdDiagnosisId = diagnose.IcdDiagnosisId,
                    Description = diagnose.Description,
                    Type = diagnose.Type
                };

                //Метод по нахождению Code, Name в DiagnosisModel

                var diagnoseModel = _mapper.Map<DiagnosisModel>(diagnoseCreateModel);
                diagnoseModel.CreateTime = DateTime.UtcNow;

                diagnoses.Add(diagnoseModel);
                _dbContext.Diagnoses.Add(diagnoseModel);
            }

            _dbContext.Inspections.Add(inspection);
            await _dbContext.SaveChangesAsync();

            //return _mapper.Map<InspectionModel>(inspection);

            return inspection.Id;
        }

        //???
        public async Task<InspectionPagedListModel> GetInspectionsAsync(
            Guid? patientId,
            bool? grouped,
            List<Guid?> icdRoots,
            int? page,
            int? size)
        {
/*            var inspections = await _dbContext.Inspections
                .Where(i => i.Patient.Id == patientId)
                .ToListAsync();

            return _mapper.Map<List<InspectionModel>>(inspections);*/

            IQueryable<InspectionModel> query = _dbContext.Inspections;

            if (patientId.HasValue)
            {
                query = query.Where(i => i.Patient.Id == patientId.Value);
            }

            // Добавляем остальные фильтры и сортировку...

            // Применяем пагинацию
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

        public async Task<PatientModel> GetPatientCardAsync(Guid id)
        {
            var patient = await _dbContext.Patients.FindAsync(id);
            if (patient == null) return null;

            return patient;

/*            return new PatientModel
            {
                Patient = _mapper.Map<PatientModel>(patient),
                Inspections = inspections
            };*/
        }

        /*        public async Task<List<InspectionModel>> SearchInspectionsAsync(Guid patientId, InspectionSearchCriteriaModel criteria)
                {
                    // Реализация поиска
                    return null;
                }*/
    }
}
