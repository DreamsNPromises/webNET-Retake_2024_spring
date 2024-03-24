using IO.Swagger.Models;
using Microsoft.EntityFrameworkCore;

namespace WebBackend_2024_Med_System.Models
{
    public class ApplicationDBContext : DbContext
    {
        public DbSet<DoctorModel> Users { get; set; }
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options)
        {
            Database.EnsureCreated();   // создаем базу данных при первом обращении
        }
    }
}
