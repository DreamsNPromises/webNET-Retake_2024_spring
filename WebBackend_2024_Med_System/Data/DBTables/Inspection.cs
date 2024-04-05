using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Xml.Linq;
using WebBackend_2024_Med_System.Models.Diagnose;
using WebBackend_2024_Med_System.Models.Doctor;
using WebBackend_2024_Med_System.Models.Inspection;
using WebBackend_2024_Med_System.Models.Patient;

namespace WebBackend_2024_Med_System.Data.DBTables
{
    public class Inspection
    {
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember(Name = "id")]
        public Guid Id { get; set; }

        [Required]
        [DataMember(Name = "createTime")]
        public DateTime? CreateTime { get; set; }

        [DataMember(Name = "date")]
        public DateTime? Date { get; set; }

        [DataMember(Name = "anamnesis")]
        public string Anamnesis { get; set; }

        [DataMember(Name = "complaints")]
        public string Complaints { get; set; }

        [DataMember(Name = "treatment")]
        public string Treatment { get; set; }

        [DataMember(Name = "conclusion")]
        public Conclusion Conclusion { get; set; }

        [DataMember(Name = "nextVisitDate")]
        public DateTime? NextVisitDate { get; set; }

        [DataMember(Name = "deathDate")]
        public DateTime? DeathDate { get; set; }

        [DataMember(Name = "baseInspectionId")]
        public Guid? BaseInspectionId { get; set; }

        [DataMember(Name = "previousInspectionId")]
        public Guid? PreviousInspectionId { get; set; }

        [DataMember(Name = "nextInspectionId")]
        public Guid? NextInspectionId { get; set; }

        [DataMember(Name = "patient")]
        public Patient Patient { get; set; }

        [DataMember(Name = "doctor")]
        public Doctor Doctor { get; set; }

        [DataMember(Name = "diagnoses")]
        public List<InspectionDiagnosis> Diagnoses { get; set; }

        [DataMember(Name = "consultations")]
        public List<Consultation> Consultations { get; set; }
    }
}
