using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Data.DBTables;
using WebBackend_2024_Med_System.Models.Consultation;
using WebBackend_2024_Med_System.Models.Diagnose;
using WebBackend_2024_Med_System.Models.Doctor;
using WebBackend_2024_Med_System.Models.IcdDiagnosis;
using WebBackend_2024_Med_System.Models.Inspection;
using WebBackend_2024_Med_System.Models.Patient;

namespace WebBackend_2024_Med_System.Services
{
    public interface IInspectionService
    {
        Task<InspectionModel> GetInspectionAsync(Guid id);
        Task<List<InspectionPreviewModel>> GetInspectionChain(Guid rootId);
    }

    public class InspectionService : IInspectionService
    {
        private readonly IMapper _mapper;
        private readonly ApplicationDBContext _dbContext;

        public InspectionService(ApplicationDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<InspectionModel> GetInspectionAsync(Guid id)
        {
            try
            {
                var inspection = await _dbContext.Inspections
                    .Include(i => i.Patient)
                    .Include(i => i.Doctor)
                    .Include(i => i.Diagnoses)
                    .Include(i => i.Consultations)
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (inspection == null) return null;

                var inspectionModel = new InspectionModel
                {
                    Id = inspection.Id,
                    CreateTime = inspection.CreateTime,
                    Date = inspection.Date,
                    Anamnesis = inspection.Anamnesis,
                    Complaints = inspection.Complaints,
                    Treatment = inspection.Treatment,
                    Conclusion = inspection.Conclusion,
                    NextVisitDate = inspection.NextVisitDate,
                    DeathDate = inspection.DeathDate,
                    BaseInspectionId = inspection.BaseInspectionId,
                    PreviousInspectionId = inspection.PreviousInspectionId,
                    Patient = _mapper.Map<Patient, PatientModel>(inspection.Patient),
                    Doctor = _mapper.Map<Doctor, DoctorModel?>(inspection.Doctor),
                    Diagnoses = _mapper.Map<List<InspectionDiagnosis>, List<DiagnosisModel>>(inspection.Diagnoses),
                    Consultations = _mapper.Map<List<Consultation>, List<InspectionConsultationModel>>(inspection.Consultations)
                };

                return inspectionModel;
            }
            catch (Exception ex)
            {
                // Здесь можно добавить логирование исключения
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Повторное возбуждение исключения для передачи его вызывающему коду
            }
        }

        public async Task<List<InspectionPreviewModel>> GetInspectionChain(Guid rootId)
        {
            try
            {
                var inspection = await _dbContext.Inspections
                        .Include(i => i.Doctor)
                        .Include(i => i.Patient)
                        .Include(i => i.Diagnoses).ThenInclude(i => i.IcdDiagnosis)
                        .FirstOrDefaultAsync(i => i.Id == rootId);

                var inspectionChain = new List<InspectionPreviewModel>();

                do
                {
                    inspectionChain.Add(new InspectionPreviewModel
                    {
                        Id = inspection.Id,
                        CreateTime = inspection.CreateTime,
                        PreviousId = inspection.PreviousInspectionId,
                        Date = inspection.Date,
                        Conclusion = inspection.Conclusion,
                        DoctorId = inspection.Doctor.Id,
                        Doctor = inspection.Doctor.Name,
                        PatientId = inspection.Patient.Id,
                        Patient = inspection.Patient.Name,
                        Diagnosis = CreateMainDiagnosisModel(inspection),
                        HasChain = inspection.PreviousInspectionId == null && inspection.NextInspectionId != null,
                        HasNested = inspection.NextInspectionId != null
                    });

                    if (inspection.NextInspectionId != null)
                    {
                        inspection = _dbContext.Inspections
                            .Include(i => i.Doctor)
                            .Include(i => i.Patient)
                            .Include(i => i.Diagnoses).ThenInclude(i => i.IcdDiagnosis)
                            .FirstOrDefault(i => i.Id == inspection.NextInspectionId);
                    }
                } while (inspection.NextInspectionId != null);

                return inspectionChain;
            }
            catch (Exception ex)
            {
                // Здесь можно добавить логирование исключения
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Повторное возбуждение исключения для передачи его вызывающему коду
            }
        }

        private static DiagnosisModel CreateMainDiagnosisModel(Inspection inspection)
        {
            var diagnosis = inspection.Diagnoses.FirstOrDefault(d => d.Type == DiagnosisType.MainEnum);

            try
            {
                if (diagnosis != null && diagnosis.IcdDiagnosis != null)
                {
                    return new DiagnosisModel
                    {
                        Id = Guid.NewGuid(),
                        CreateTime = diagnosis.CreateTime,
                        Code = diagnosis.IcdDiagnosis.MkbCode,
                        Name = diagnosis.IcdDiagnosis.MkbName,
                        Description = diagnosis.Description,
                        Type = diagnosis.Type
                    };
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                // Здесь можно добавить логирование исключения
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Повторное возбуждение исключения для передачи его вызывающему коду
            }
        }
    }
}
