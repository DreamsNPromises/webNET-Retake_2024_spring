using IO.Swagger.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Xml.Linq;
using WebBackend_2024_Med_System.Models.Inspection;

namespace WebBackend_2024_Med_System.Data.DBTables
{
    public class Patient
    {
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember(Name = "id")]
        public Guid? Id { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [DataMember(Name = "createTime")]
        public DateTime? CreateTime { get; set; }

        [Required]
        [MinLength(1)]
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "birthday")]
        public DateTime? Birthday { get; set; }

        [Required]
        [DataMember(Name = "gender")]
        public Gender Gender { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public List<InspectionModel> Inspections { get; set; }
    }
}
