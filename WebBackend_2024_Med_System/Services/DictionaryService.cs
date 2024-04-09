using AutoMapper.QueryableExtensions;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Authentication;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Data.DBTables;
using WebBackend_2024_Med_System.Models;
using WebBackend_2024_Med_System.Models.Patient;
using WebBackend_2024_Med_System.Models.Speciality;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using WebBackend_2024_Med_System.Models.IcdDiagnosis;
using System.Xml.Linq;

namespace WebBackend_2024_Med_System.Services
{
    public interface IDictionaryService
    {
        bool SpecialityExists2(Guid id);
        Task<SpecialtiesPagedListModel> GetSpecialitiesList(string? name, int? page, int? size);
        Task<List<Icd10RecordModel>> GetRootDiagnoses();
        Task<Icd10SearchModel> GetDiagnosesList(string? request, int? page, int? size);
        List<string> GetIcdRootCodes(List<int> icdRoots);
    }

    public class DictionaryService : IDictionaryService
    {
        private readonly IMapper _mapper;
        private readonly ApplicationDBContext _dbContext;

        public DictionaryService(ApplicationDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<SpecialtiesPagedListModel> GetSpecialitiesList(string? name, int? page, int? size)
        {
            IQueryable<Speciality> query = _dbContext.Specialities;

            if (page.HasValue && page <= 0 || size.HasValue && size <= 0)
            {
                throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Неправильные значения страницы или размера страницы" } };
            }

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(p => p.Name.Contains(name));
            }

            if (page.HasValue && size.HasValue)
            {
                query = query.Skip((page.Value - 1) * size.Value).Take(size.Value);
            }

            var specialities = await query.ToListAsync();

            var specialitiesCount = await query.CountAsync();

            PageInfoModel pagination = new PageInfoModel
            {
                Size = size ?? specialitiesCount,
                Count = specialitiesCount,
                Current = page ?? 1
            };

            SpecialtiesPagedListModel response = new SpecialtiesPagedListModel
            {
                Specialties = specialities,
                Pagination = pagination
            };

            return response;
        }

        public async Task<List<Icd10RecordModel>> GetRootDiagnoses()
        {
            var diagnoses = await _dbContext.Diagnoses
                .Where(d => d.ParentId == null)
                //С таким маппером приложение отрабатывает ооочень долго (зависает)
                //Без него тоже
                //.ProjectTo<Icd10RecordModel>(_mapper.ConfigurationProvider)
                .Select(diagnosis => new Icd10RecordModel
                {
                    Id = diagnosis.Id,
                    CreateTime = diagnosis.CreateTime,
                    Name = diagnosis.MkbName,
                    Code = diagnosis.MkbCode
                })
                .ToListAsync();

            return diagnoses;
        }

        public async Task<Icd10SearchModel> GetDiagnosesList(string? request, int? page, int? size)
        {
            IQueryable<Diagnosis> query = _dbContext.Diagnoses;

            if (page.HasValue && page <= 0 || size.HasValue && size <= 0)
            {
                throw new Exception { Data = { [StatusCodes.Status400BadRequest.ToString()] = "Неправильные значения страницы или размера страницы" } };
            }

            if (!string.IsNullOrEmpty(request))
            {
                query = query.Where(d => d.MkbName.ToLower().Contains(request.ToLower()) || d.MkbCode.ToLower().Contains(request.ToLower()));
            }

            if (page.HasValue && size.HasValue)
            {
                query = query.Skip((page.Value - 1) * size.Value).Take(size.Value);
            }

            var records = await query.ToListAsync();

            var recordsCount = await query.CountAsync();

            var mappedRecords = _mapper.Map<List<Icd10RecordModel>>(records);

            PageInfoModel pagination = new PageInfoModel
            {
                Size = size ?? recordsCount,
                Count = recordsCount,
                Current = page ?? 1
            };

            Icd10SearchModel response = new Icd10SearchModel
            {
                Records = mappedRecords,
                Pagination = pagination
            };

            return response;
        }

        public bool SpecialityExists2(Guid id)
        {
            return _dbContext.Specialities.FirstOrDefault(s => s.Id == id) != null;
        }

        public List<string> GetIcdRootCodes(List<int> icdRoots)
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
        }
    }
}
