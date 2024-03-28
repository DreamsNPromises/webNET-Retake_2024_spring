using IO.Swagger.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Xml.Linq;

namespace WebBackend_2024_Med_System.Data.DBTables
{
    public class Doctor
    {
        [Key]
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

        [Required]
        [DataMember(Name = "password")]
        public string Password { get; set; }

        [DataMember(Name = "birthday")]
        public DateTime? Birthday { get; set; }
        [Required]

        [DataMember(Name = "gender")]
        public Gender Gender { get; set; }

        [Required]
        [EmailAddress]
        [DataMember(Name = "email")]
        public string Email { get; set; }

        [DataMember(Name = "phone")]
        public string Phone { get; set; }

        [Required]
        public Guid SpecialityId { get; set; }

        public Speciality Speciality { get; set; }
    }
}
