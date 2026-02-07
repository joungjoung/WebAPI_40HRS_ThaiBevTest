using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI_40HRS_ThaiBevTest.Entity
{
    public class ProfileEntity
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [ForeignKey(nameof(User))]
        public required int IdUser { get; set; }
        
        [Required]
        public required string FileName { get; set; }
        
        [Required]
        public required string FileData { get; set; } // Base64 string

        // Navigation Property: ชี้กลับไปที่ User
        public UserEntity? User { get; set; }
    }
}
