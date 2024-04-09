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
        public DbSet<Consultation> Consultations { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Diagnosis> Diagnoses { get; set; }
        public DbSet<Speciality> Specialities { get; set; }
        public DbSet<Token> InvalidTokens { get; set; }

        /*        protected override void OnModelCreating(ModelBuilder modelBuilder)
                {
                    modelBuilder.Entity<Diagnosis>().HasIndex(x => x.Id);

                    base.OnModelCreating(modelBuilder);
                }*/
    }
}
