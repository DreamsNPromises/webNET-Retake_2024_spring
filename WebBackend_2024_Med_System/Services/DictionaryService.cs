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

namespace WebBackend_2024_Med_System.Services
{
    public interface IDictionaryService
    {
        bool SpecialityExists(Guid id);
        Task<SpecialtiesPagedListModel> GetSpecialitiesList(string? name, int? page, int? size);
        Task<List<Icd10RecordModel>> GetRootDiagnoses();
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

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(p => p.Name.Contains(name));
            }

            /*            var specialities = _dbContext.Specialities.OrderBy(s => s.Name).AsQueryable();*/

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

        public bool SpecialityExists(Guid id)
        {
            return _dbContext.Specialities.FirstOrDefault(s => s.Id == id) != null;
        }
    }
}
