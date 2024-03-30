using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using WebBackend_2024_Med_System.Models.Diagnose;

namespace WebBackend_2024_Med_System.Data.DBTables
{
    public class Diagnosis
    {
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember(Name = "id")]
        public Guid? Id { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [DataMember(Name = "createTime")]
        public DateTime? CreateTime { get; set; }

        //Code - по факту код диагноза в ICD-10 (МКБ-10)
        [Required]
        [MinLength(1)]
        [DataMember(Name = "code")]
        public string IcdCode { get; set; }

        [Required]
        [MinLength(1)]
        [DataMember(Name = "name")]
        public string IcdName { get; set; }

        [DataMember(Name = "description")]
        public string Description { get; set; }

        public Inspection Inspection { get; set; }

        [Required]
        [DataMember(Name = "type")]
        public DiagnosisType Type { get; set; }
    }
}
