using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Xml.Linq;

namespace WebBackend_2024_Med_System.Data.DBTables
{
    public class Speciality
    {
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember(Name = "id")]
        public Guid Id { get; set; }

        [Required]
        [MinLength(1)]
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [DataMember(Name = "createTime")]
        public DateTime CreateDate { get; set; }
    }
}
