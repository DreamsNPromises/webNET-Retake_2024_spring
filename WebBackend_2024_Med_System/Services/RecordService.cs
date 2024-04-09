using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Models.Consultation;
using WebBackend_2024_Med_System.Models.Diagnose;
using WebBackend_2024_Med_System.Models.IcdDiagnosis;
using WebBackend_2024_Med_System.Models.Inspection;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebBackend_2024_Med_System.Services
{
    public interface IRecordService
    {
        Task<IcdRootsReportModel> GetIcdRootsReport(DateTime start, DateTime end, List<int> icdRoots);
    }

    public class RecordService : IRecordService
    {
        private readonly IMapper _mapper;
        private readonly ApplicationDBContext _dbContext;
        private readonly IDictionaryService _dictionaryService;

        public RecordService(ApplicationDBContext dbContext, IMapper mapper, IDictionaryService dictionaryService)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _dictionaryService = dictionaryService;
        }

        public async Task<IcdRootsReportModel> GetIcdRootsReport(DateTime start, DateTime end, List<int> icdRoots)
        {
            //TODO Проверка даты тут
            if (start > end) 
            {
                throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Введены невалидные даты" } };
            }

            List<string> icdRootMkbCodes;

            if (icdRoots.Count != 0)
            {
                icdRootMkbCodes = _dictionaryService.GetIcdRootCodes(icdRoots.Distinct().ToList());
            }
            else
            {
                icdRootMkbCodes = _dbContext.Diagnoses
                    .Where(d => d.ParentId == null)
                    .Select(d => d.MkbCode)
                    .ToList();
            }

            /*            var inspections = _dbContext.Inspections
                            .Include(i => i.Diagnoses).ThenInclude(d => d.IcdDiagnosis)
                            .Where(i => i.Diagnoses.Any(d => icdRootMkbCodes.Contains(d.IcdDiagnosis.Id.ToString())) && i.Date >= start && i.Date <= end)
                            .ToList();*/

            var inspections = _dbContext.Inspections
                .Include(i => i.Patient)
                .Include(i => i.Diagnoses).ThenInclude(d => d.IcdDiagnosis)
                .Where(i => i.Date >= start && i.Date <= end)
                .ToList();
            var records = new List<IcdRootsReportRecordModel>();
            var summaryByRoot = new Dictionary<string, int>();

            foreach (var rootCode in icdRootMkbCodes)
            {
                summaryByRoot.Add(rootCode, 0);
            }



            var patientsAndVisits = new Dictionary<Guid, Dictionary<string, int>>();

            foreach (var inspection in inspections)
            {
                if (!patientsAndVisits.ContainsKey(inspection.Patient.Id))
                {
                    patientsAndVisits.Add(inspection.Patient.Id, new Dictionary<string, int>());

                    foreach (var rootCode in icdRootMkbCodes)
                    {
                        patientsAndVisits[inspection.Patient.Id].Add(rootCode, 0);
                    }
                }

                //Работает при условии, что если у осмотра может быть указан сразу Root Code, то тогда осмотр с ним не будет засчитываться,
                //ибо IcdDiagnosis.RootCode будет равен null
                var mainDiagnosisRootCode = inspection.Diagnoses.First(d => d.Type == DiagnosisType.MainEnum).IcdDiagnosis.RootCode;

                if (mainDiagnosisRootCode != null && patientsAndVisits[inspection.Patient.Id].ContainsKey(mainDiagnosisRootCode))
                {
                    patientsAndVisits[inspection.Patient.Id][mainDiagnosisRootCode]++;
                }
            }



            foreach (var patient in patientsAndVisits)
            {
                foreach (var visit in patient.Value)
                {
                    if (visit.Value == 0)
                    {
                        patient.Value.Remove(visit.Key);
                    }
                    else
                    {
                        summaryByRoot[visit.Key] += visit.Value;
                    }
                }

                var patientEntity = _dbContext.Patients
                    .First(p => p.Id == patient.Key);

                records.Add(new IcdRootsReportRecordModel
                {
                    PatientName = patientEntity.Name,
                    PatientBirthdate = patientEntity.Birthday,
                    Gender = patientEntity.Gender,
                    VisitsByRoot = patient.Value
                });
            }

            return new IcdRootsReportModel
            {
                Filters = new IcdRootsReportFiltersModel
                {
                    Start = start,
                    End = end,
                    IcdRoots = icdRootMkbCodes
                },
                Records = records,
                SummaryByRoot = summaryByRoot
            };


            /*
             List<string> icdRootMkbCodes = icdRoots.Count == 0 ?
                _dictionaryService.GetIcdRootCodes(icdRoots.Distinct().ToList()) :
                _dbContext.Diagnoses
                    .Where(d => d.ParentId == null)
                    .Select(d => d.MkbCode)
                    .ToList();

            var inspections = _dbContext.Inspections
                .Include(i => i.Diagnoses).ThenInclude(d => d.IcdDiagnosis)
                .Where(i => i.Diagnoses.Any(d => icdRootMkbCodes.Contains(d.IcdDiagnosis.Id.ToString())) && i.Date >= start && i.Date <= end)
                .ToList();

            var records = new List<IcdRootsReportRecordModel>();
            var summaryByRoot = new Dictionary<string, int>();

            foreach (var rootCode in icdRootMkbCodes)
            {
                summaryByRoot.Add(rootCode, 0);
            }

            foreach (var inspection in inspections)
            {
                var patientId = inspection.Patient.Id;

                var existingRecord = records.FirstOrDefault(r => r.PatientName == inspection.Patient.Name &&
                                                                  r.PatientBirthdate == inspection.Patient.Birthday &&
                                                                  r.Gender == inspection.Patient.Gender);

                if (existingRecord == null)
                {
                    var patientVisitsByRoot = new Dictionary<string, int>();

                    foreach (var rootCode in icdRootMkbCodes)
                    {
                        patientVisitsByRoot.Add(rootCode, 0);
                    }

                    records.Add(new IcdRootsReportRecordModel
                    {
                        PatientName = inspection.Patient.Name,
                        PatientBirthdate = inspection.Patient.Birthday,
                        Gender = inspection.Patient.Gender,
                        VisitsByRoot = patientVisitsByRoot
                    });

                    existingRecord = records.Last();
                }

                foreach (var diagnosis in inspection.Diagnoses)
                {
                    var rootCode = diagnosis.IcdDiagnosis.RootCode;

                    if (rootCode != null && icdRootMkbCodes.Contains(rootCode))
                    {
                        summaryByRoot[rootCode]++;
                        existingRecord.VisitsByRoot[rootCode]++;
                    }
                }
            }

            records.RemoveAll(r => r.VisitsByRoot.Values.All(v => v == 0));

            return new IcdRootsReportModel
            {
                Filters = new IcdRootsReportFiltersModel
                {
                    Start = start,
                    End = end,
                    IcdRoots = icdRootMkbCodes
                },
                Records = records,
                SummaryByRoot = summaryByRoot
            };
             */
        }
    }
}
