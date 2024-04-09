using System.ComponentModel.DataAnnotations;

namespace WebBackend_2024_Med_System.Data.DBTables
{
    public class Token
    {
        [Key]
        [Required]
        public string InvalidToken { get; set; }
        
        [Required]
        public DateTime ExpiredDate { get; set; }
    }
}
