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
        [DataMember(Name = "createTime")]
        public DateTime CreateDate { get; set; }

        // Пустой конструктор без параметров для EF Core,
        // Чтобы он мог создавать объекты, при получении их из БД
        public Speciality()
        {
            CreateDate = DateTime.UtcNow;
        }

        public Speciality(string specialityName) 
        {
            Name = specialityName;
            CreateDate = DateTime.UtcNow;
        }
    }
}
