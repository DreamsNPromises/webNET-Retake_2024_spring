using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Authentication;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Data.DBTables;
using WebBackend_2024_Med_System.Models;
using WebBackend_2024_Med_System.Models.Patient;
using WebBackend_2024_Med_System.Models.Speciality;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebBackend_2024_Med_System.Services
{
    public interface IDictionaryService
    {
        bool SpecialityExists(Guid id);
        Task<SpecialtiesPagedListModel> GetSpecialitiesList(string? name, int? page, int? size);
    }

    public class DictionaryService : IDictionaryService
    {
        private readonly ApplicationDBContext _dbContext;

        public DictionaryService(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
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

        public bool SpecialityExists(Guid id)
        {
            return _dbContext.Specialities.FirstOrDefault(s => s.Id == id) != null;
        }
    }
}
