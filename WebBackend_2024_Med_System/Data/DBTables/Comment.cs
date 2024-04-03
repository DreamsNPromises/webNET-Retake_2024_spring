using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;

namespace WebBackend_2024_Med_System.Data.DBTables
{
    public class Comment
    {
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [DataMember(Name = "id")]
        public Guid Id { get; set; }

        [Required]
        [DataMember(Name = "createTime")]
        public DateTime CreateTime { get; set; }

        //[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [DataMember(Name = "modifiedDate")]
        public DateTime? ModifiedDate { get; set; }

        [Required]
        [MinLength(1)]
        [DataMember(Name = "content")]
        public string Content { get; set; }

        //[Required] Изменить потом на обязательное
        [DataMember(Name = "author")]
        public Doctor? Author { get; set; }

        [Required]
        [DataMember(Name = "consultation")]
        public Consultation Consultation { get; set; }

        [DataMember(Name = "parent")]
        public Comment? Parent { get; set; }

        [DataMember(Name = "comments")]
        public List<Comment> ChildComments { get; set; }
    }
}
