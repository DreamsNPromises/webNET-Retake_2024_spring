using IO.Swagger.Models;
using Microsoft.EntityFrameworkCore;

namespace WebBackend_2024_Med_System.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
                : base(options)
        {
        }

        public DbSet<DoctorModel> Doctors { get; set; }
    }
}
