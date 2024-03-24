using IO.Swagger.Models;
using Microsoft.EntityFrameworkCore;

namespace WebBackend_2024_Med_System.Data
{
    public class ApplicationDBContext : DbContext
    {
        protected readonly IConfiguration _configuration;

        public ApplicationDBContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(_configuration.GetConnectionString("DefaultConnection"));
        }

        public DbSet<DoctorModel> Doctors { get; set; }
    }
}
