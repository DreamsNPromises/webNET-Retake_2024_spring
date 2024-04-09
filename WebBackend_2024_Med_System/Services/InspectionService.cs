using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Security.Authentication;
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
        Task PutInspection(Guid Id, InspectionEditModel model);

        void ValidateDiagnoses(List<DiagnosisCreateModel> diagnoses);
        int MainDiagnosesCount(List<DiagnosisCreateModel> diagnoses);
        void ValidateConclusions(Inspection inspection);
        bool HasDeathInspection(Patient patient);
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
            var inspection = await _dbContext.Inspections
                .Include(i => i.Patient)
                .Include(i => i.Doctor)
                .Include(i => i.Diagnoses)
                .Include(i => i.Consultations)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (inspection == null)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Осмотр с таким ID не найден" } };
            }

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

        public async Task<List<InspectionPreviewModel>> GetInspectionChain(Guid rootId)
        {
            var inspection = await _dbContext.Inspections
                    .Include(i => i.Doctor)
                    .Include(i => i.Patient)
                    .Include(i => i.Diagnoses).ThenInclude(i => i.IcdDiagnosis)
                    .FirstOrDefaultAsync(i => i.Id == rootId);

            if (inspection == null)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Осмотр с таким ID не найден" } };
            }

            if (inspection.PreviousInspectionId != null)
            {
                throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр не является корневым" } };
            }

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

        //TODO Разобраться где используется метод и что возвращать в else
        private static DiagnosisModel CreateMainDiagnosisModel(Inspection inspection)
        {
            var diagnosis = inspection.Diagnoses.FirstOrDefault(d => d.Type == DiagnosisType.Main);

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


        public async Task PutInspection(Guid Id, InspectionEditModel model)
        {
            var inspection = await _dbContext.Inspections
                .Include(i => i.Diagnoses)
                .FirstOrDefaultAsync(i => i.Id == Id);

            if (inspection == null)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Осмотр с таким ID не найден" } };
            }

            _dbContext.InspectionDiagnoses.RemoveRange(inspection.Diagnoses);

            inspection.Anamnesis = model.Anamnesis;
            inspection.Complaints = model.Complaints;
            inspection.Treatment = model.Treatment;
            inspection.Conclusion = model.Conclusion;
            inspection.NextVisitDate = model.NextVisitDate;
            inspection.DeathDate = model.DeathDate;

            //Не понятно, можно ли изменить осмотр и сделать заключение "Смерть"
            ValidateConclusions(inspection);

            ValidateDiagnoses(model.Diagnoses);

            inspection.Diagnoses = null;

            var newDiagnoses = new List<InspectionDiagnosis>();

            foreach (var diagnosisModel in model.Diagnoses)
            {
                var diagnoseCreateModel = _mapper.Map<DiagnosisCreateModel>(diagnosisModel);

                //Тут должен быть метод по нахождению Code, Name в DiagnosisModel
                //UPD Или не нужен

                var IcdDiagnosis = _dbContext.Diagnoses.FirstOrDefault(i => i.Id == diagnoseCreateModel.IcdDiagnosisId);

                //Обработка, что диагноз Icd-10 с таким id существует
                if (IcdDiagnosis == null)
                {
                    throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "Диагноз МКБ-10 с таким ID не найден" } };
                }

                var diagnoseEntity = new InspectionDiagnosis
                {
                    CreateTime = DateTime.UtcNow,
                    IcdDiagnosis = IcdDiagnosis,
                    Description = diagnosisModel.Description,
                    Inspection = inspection,
                    Type = diagnosisModel.Type,
                };

                inspection.Diagnoses.Add(diagnoseEntity);

                _dbContext.InspectionDiagnoses.Add(diagnoseEntity);
            }

            await _dbContext.SaveChangesAsync();
        }

        public void ValidateDiagnoses(List<DiagnosisCreateModel> diagnoses)
        {
            if (MainDiagnosesCount(diagnoses) != 1)
            {
                throw new Exception { Data = { [StatusCodes.Status404NotFound.ToString()] = "У осмотра должен быть только один главный диагноз" } };
            }
        }

        public int MainDiagnosesCount(List<DiagnosisCreateModel> diagnoses)
        {
            return diagnoses.Count(diagnosis => diagnosis.Type == DiagnosisType.Main);
        }

        public void ValidateConclusions(Inspection inspection)
        {
            switch (inspection.Conclusion)
            {
                case Conclusion.Disease:
                    if (inspection.NextVisitDate == null)
                    {
                        throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр с диагнозом \"Болезнь\" должен иметь дату следующего осмотра" } };
                    }
                    if (inspection.DeathDate != null)
                    {
                        throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр с диагнозом \"Болезнь\" не может иметь дату смерти" } };
                    }
                    break;
                case Conclusion.Recovery:
                    if (inspection.DeathDate != null)
                    {
                        throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр с диагнозом \"Выздоровление\" не может иметь дату смерти" } };
                    }
                    break;
                case Conclusion.Death:
                    if (inspection.DeathDate == null)
                    {
                        throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр с диагнозом \"Смерть\" должен иметь дату смерти" } };
                    }
                    break;
                default:
                    break;
            }

            if (inspection.Conclusion != Conclusion.Disease && inspection.NextVisitDate != null)
            {
                throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр с диагнозом \"Смерть\" или \"Выздоровление\" не может иметь дату следующего визита" } };
            }

            if (inspection.NextVisitDate != null)
            {
                if (inspection.NextVisitDate < inspection.Date)
                {
                    throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Следующий осмотр не может быть раньше текущего" } };
                }
            }
        }

        /*private void ValidateConclusions(Conclusion conclusion, DateTime? nextVisitDate, DateTime? deathDate, DateTime visitDate)
        {
            switch (conclusion)
            {
                case Conclusion.Disease:
                    if (nextVisitDate == null)
                    {
                        throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр с диагнозом \"Болезнь\" должен иметь дату следующего осмотра" } };
                    }
                    if (deathDate != null)
                    {
                        throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр с диагнозом \"Болезнь\" не может иметь дату смерти" } };
                    }
                    break;
                case Conclusion.Recovery:
                    if (deathDate != null)
                    {
                        throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр с диагнозом \"Выздоровление\" не может иметь дату смерти" } };
                    }
                    break;
                case Conclusion.Death:
                    if (deathDate == null)
                    {
                        throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр с диагнозом \"Смерть\" должен иметь дату смерти" } };
                    }
                    break;
                default:
                    break;
            }

            if (conclusion != Conclusion.Disease && nextVisitDate != null)
            {
                throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Осмотр с диагнозом \"Смерть\" или \"Выздоровление\" не может иметь дату следующего визита" } };
            }

            if (nextVisitDate != null)
            {
                if (nextVisitDate < visitDate)
                {
                    throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Следующий осмотр не может быть раньше текущего" } };
                }
            }
        }*/

        public bool HasDeathInspection(Patient patient)
        {
            return patient.Inspections.Any(i => i.Conclusion == Conclusion.Death);
        }
    }
}
