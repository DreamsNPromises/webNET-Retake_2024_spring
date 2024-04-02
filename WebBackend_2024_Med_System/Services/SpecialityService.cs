using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WebBackend_2024_Med_System.Data;
using WebBackend_2024_Med_System.Data.DBTables;

namespace WebBackend_2024_Med_System.Services
{
    public interface ISpecialityService
    {
        Task LoadSpecialities();
    }

    public class SpecialityService : ISpecialityService
    {
        private readonly ApplicationDBContext _dbContext;

        public SpecialityService(ApplicationDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
        }

        public async Task LoadSpecialities()
        {
            string[] specialityNames = new string[]
            {
                "Акушер-гинеколог",
                "Анестезиолог-реаниматолог",
                "Дерматовенеролог",
                "Инфекционист",
                "Кардиолог",
                "Невролог",
                "Онколог",
                "Отоларинголог",
                "Офтальмолог",
                "Офтальмолог",
                "Психиатр",
                "Психолог",
                "Рентгенолог",
                "Стоматолог",
                "Терапевт",
                "УЗИ-специалист",
                "Уролог",
                "Хирург",
                "Эндокринолог"
            };

            foreach (var name in specialityNames)
            {
                if (!_dbContext.Specialities.Any(s => s.Name == name))
                {
                    _dbContext.Specialities.Add(new Speciality(name));
                }
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}
