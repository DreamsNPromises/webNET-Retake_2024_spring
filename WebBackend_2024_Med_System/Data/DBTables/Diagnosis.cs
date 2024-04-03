using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using WebBackend_2024_Med_System.Models.Diagnose;

namespace WebBackend_2024_Med_System.Data.DBTables
{
    public class Diagnosis
    {
        //Я не смог нормально сделать тип
        //Я сюда вставлял - int, short, Int32, BigInter
        //А он всё равно преобразует это в uuid в БД и пишет ошибку при update-database
        //Помогло удаление всех миграция и снапшота))
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember(Name = "id")]
        public int Id { get; set; }

        [Required]
        [DataMember(Name = "createTime")]
        public DateTime CreateTime { get; set; }

        public string Actual { get; set; }

        //Code - по факту код диагноза в ICD-10 (МКБ-10)
        [Required]
        [MinLength(1)]
        [DataMember(Name = "code")]
        public string MkbCode { get; set; }

        [Required]
        [MinLength(1)]
        [DataMember(Name = "name")]
        public string MkbName { get; set; }

        [Required]
        [MinLength(1)]
        [DataMember(Name = "recCode")]
        public string RecCode { get; set; }

        public int? ParentId { get; set; }

        [MinLength(1)]
        public string? RootCode { get; set; }
    }
}
