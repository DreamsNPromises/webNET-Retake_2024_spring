using IO.Swagger.Models;
using Microsoft.EntityFrameworkCore;
using System;
using WebBackend_2024_Med_System.Data;

namespace WebBackend_2024_Med_System.Services
{
    public interface IDictionaryService
    {
        bool SpecialityExists(Guid id);
    }

    public class DictionaryService : IDictionaryService
    {
        private readonly ApplicationDBContext _dbContext;

        public DictionaryService(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public bool SpecialityExists(Guid id)
        {
            return _dbContext.Specialities.FirstOrDefault(s => s.Id == id) != null;
        }
    }
}
