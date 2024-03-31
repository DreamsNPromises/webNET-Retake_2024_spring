using IO.Swagger.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Xml.Linq;
using WebBackend_2024_Med_System.Models.Consultation;

namespace WebBackend_2024_Med_System.Data.DBTables
{
    public class Consultation
    {
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember(Name = "id")]
        public Guid? Id { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [DataMember(Name = "createTime")]
        public DateTime CreateTime { get; set; }

        [DataMember(Name = "inspectionId")]
        public Inspection Inspection { get; set; }

        [DataMember(Name = "speciality")]
        public Speciality Speciality { get; set; }

        [DataMember(Name = "comments")]
        public List<Comment> Comments { get; set; }
    }
}
