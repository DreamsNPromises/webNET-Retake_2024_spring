using Microsoft.EntityFrameworkCore;
using WebBackend_2024_Med_System.Models.Diagnose;
using WebBackend_2024_Med_System.Models.Doctor;
using WebBackend_2024_Med_System.Models.Inspection;
using WebBackend_2024_Med_System.Models.Patient;

namespace WebBackend_2024_Med_System.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
                : base(options)
        {
        }

        public DbSet<DoctorModel> Doctors { get; set; }
        public DbSet<PatientModel> Patients { get; set; }
        public DbSet<InspectionModel> Inspections { get; set; }
        public DbSet<DiagnosisModel> Diagnoses { get; set; }
    }
}
