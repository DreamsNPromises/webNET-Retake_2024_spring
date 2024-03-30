using Microsoft.EntityFrameworkCore;
using WebBackend_2024_Med_System.Data.DBTables;

namespace WebBackend_2024_Med_System.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
                : base(options)
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Inspection> Inspections { get; set; }
        public DbSet<InspectionDiagnosis> InspectionDiagnoses { get; set; }
    }
}
