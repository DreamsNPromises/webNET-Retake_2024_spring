using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Security.Claims;
using System.Xml.Linq;
using System.Linq;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Data.DBTables;
using WebBackend_2024_Med_System.Models;
using WebBackend_2024_Med_System.Models.Consultation;
using WebBackend_2024_Med_System.Models.Diagnose;
using WebBackend_2024_Med_System.Models.Doctor;
using WebBackend_2024_Med_System.Models.Inspection;
using WebBackend_2024_Med_System.Models.Patient;
using System.Security.Authentication;

namespace WebBackend_2024_Med_System.Services
{
    public interface IPatientService
    {
        Task<Guid> CreatePatientAsync(PatientCreateModel model);
        Task<PatientPagedListModel> GetPatientsAsync(
            string? name,
            List<Conclusion>? conclusions,
            PatientSorting sorting,
            bool? scheduledVisits,
            bool? onlyMine,
            int? page,
            int? size,
            string doctorEmail);
        Task<Guid?> CreateInspectionAsync(Guid? patientId, InspectionCreateModel model, string doctorEmail);
        Task<InspectionPagedListModel> GetInspectionsAsync(
            Guid? patientId,
            bool? grouped,
            List<Guid?> icdRoots,
            int? page,
            int? size);
        Task<Patient> GetPatientCardAsync(Guid patientId);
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

        public async Task<Guid> CreatePatientAsync(PatientCreateModel model)
        {
            var patient = _mapper.Map<Patient>(model);
            patient.CreateTime = DateTime.UtcNow;

            _dbContext.Patients.Add(patient);
            await _dbContext.SaveChangesAsync();

            return patient.Id;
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
            IQueryable<Patient> query = _dbContext.Patients;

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

            IQueryable<PatientModel> patientQuery = query.Select(p => _mapper.Map<PatientModel>(p));

            var patients = await patientQuery.ToListAsync();

            var patientsCount = await patientQuery.CountAsync();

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

        public async Task<Guid?> CreateInspectionAsync(Guid? patientId, InspectionCreateModel model, string doctorEmail)
        {
            try
            {
                var patient = await _dbContext.Patients.FindAsync(patientId);

                if (patient == null)
                    return null;

                var inspection = _mapper.Map<Inspection>(model);
                inspection.Patient = patient;

                var doctor = await _doctorService.GetDoctorByEmailAsync("user@example.com");
                inspection.Doctor = doctor;

                //Вначале мы передаём код IcdDiagnosisId
                //Затем по нему заполняются поля в Diagnosis
                var diagnoses = new List<InspectionDiagnosis>();

                foreach (var diagnose in model.Diagnoses)
                {
                    var diagnoseCreateModel = _mapper.Map<DiagnosisCreateModel>(diagnose);

                    //Тут должен быть метод по нахождению Code, Name в DiagnosisModel
                    //Или не нужен

                    var IcdDiagnosis = _dbContext.Diagnoses.FirstOrDefault(i => i.Id == diagnoseCreateModel.IcdDiagnosisId);

                    //Обработка, что диагноз Icd-10 с таким id существует

                    var diagnoseEntity = new InspectionDiagnosis
                    {
                        CreateTime = DateTime.UtcNow,
                        IcdDiagnosis = IcdDiagnosis,
                        Description = diagnose.Description,
                        Inspection = inspection,
                        Type = diagnose.Type,
                    };

                    diagnoses.Add(diagnoseEntity);
                    _dbContext.InspectionDiagnoses.Add(diagnoseEntity);
                }

                var consultations = new List<Consultation>();

                foreach (var consultation in model.Consultations)
                {
                    var consultationCreateModel = _mapper.Map<ConsultationCreateModel>(consultation);

                    //var consultationCommentCreateModel = _mapper.Map<InspectionCommentCreateModel>(consultation.Comment);

                    //Возможно эта строчка не нужна если он вдруг додумается consultation.Comment взять
                    //consultationCreateModel.Comment = consultationCommentCreateModel;

                    var speciality = await _dbContext.Specialities.FindAsync(consultationCreateModel.SpecialityId);

                    var consultationEntity = _mapper.Map<Consultation>(consultationCreateModel);
                    consultationEntity.Inspection = inspection;
                    consultationEntity.CreateTime = DateTime.UtcNow;
                    consultationEntity.Speciality = speciality;

                    Console.WriteLine("COMMENT CONTENT: " + consultation.Comment.Content);

                    _dbContext.Consultations.Add(consultationEntity);

                    var comment = new Comment
                    {
                        Content = consultation.Comment.Content,
                        CreateTime = DateTime.UtcNow,
                        Author = doctor,
                        Consultation = consultationEntity
                    };

                    _dbContext.Comments.Add(comment);

                    consultationEntity.Comments.Add(comment);

                    consultations.Add(consultationEntity);
                    _dbContext.Consultations.Add(consultationEntity);
                }

                inspection.Consultations = consultations;
                inspection.Diagnoses = diagnoses;
                inspection.CreateTime = DateTime.UtcNow;

                _dbContext.Inspections.Add(inspection);
                await _dbContext.SaveChangesAsync();

                return inspection.Id;
            }
            catch (Exception ex)
            {
                // Здесь можно добавить логирование исключения
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Повторное возбуждение исключения для передачи его вызывающему коду
            }
        }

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
            try
            {
                IQueryable<Inspection> query = _dbContext.Inspections;

                if (patientId.HasValue)
                {
                    query = query.Where(i => i.Patient.Id == patientId.Value);
                }

                if (grouped.Value == true)
                {
                    query = query.Where(i => i.PreviousInspectionId == null);
                }
/*
                if (icdRoots.Count != 0)
                {
                    var icdRootCodes = GetIcdRootCodes(icdRoots.Distinct().ToList());

                    query = query
                        .Where(i => i.Diagnoses
                        .Any(d => d.Type == DiagnosisType.MainEnum && icdRootCodes.Contains(d.IcdDiagnosis.RootCode)));
                }*/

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
            catch (Exception ex)
            {
                // Здесь можно добавить логирование исключения
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Повторное возбуждение исключения для передачи его вызывающему коду
            }
        }

/*        public List<string> GetIcdRootCodes(List<Guid> icdRoots)
        {
            var icdRootCodes = new List<string>();

            foreach (var diagnosisId in icdRoots)
            {
                var diagnosis = _dbContext.Diagnoses.FirstOrDefault(d => d.Id == diagnosisId);

                if (diagnosis == null)
                {
                    throw new KeyNotFoundException($"Diagnosis with ID {diagnosisId} not found in the database");
                }

                if (diagnosis.ParentId != null)
                {
                    throw new InvalidCredentialException($"Diagnosis with ID {diagnosisId} is not a root diagnosis");
                }

                icdRootCodes.Add(diagnosis.MkbCode);
            }

            return icdRootCodes;
        }*/

        public async Task<Patient> GetPatientCardAsync(Guid id)
        {
            var patient = await _dbContext.Patients.FindAsync(id);

            if (patient == null) return null;

            return patient;
        }

        /*        public async Task<List<InspectionModel>> SearchInspectionsAsync(Guid patientId, InspectionSearchCriteriaModel criteria)
                {
                    // Реализация поиска
                    return null;
                }*/
    }
}
