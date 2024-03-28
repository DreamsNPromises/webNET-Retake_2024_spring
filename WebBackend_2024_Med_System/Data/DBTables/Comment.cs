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
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [DataMember(Name = "createTime")]
        public DateTime CreateTime { get; set; }

        [DataMember(Name = "modifiedDate")]
        public DateTime? ModifiedDate { get; set; }

        [Required]
        [MinLength(1)]
        [DataMember(Name = "content")]
        public string Content { get; set; }

        [Required]
        [DataMember(Name = "authorId")]
        public Guid? AuthorId { get; set; }

        [Required]
        [MinLength(1)]
        [DataMember(Name = "author")]
        public string Author { get; set; }

        [DataMember(Name = "parentId")]
        public Guid? ParentId { get; set; }
    }
}
