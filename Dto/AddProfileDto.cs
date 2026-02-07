using System.ComponentModel.DataAnnotations;

namespace WebAPI_40HRS_ThaiBevTest.Dto
{
    public class AddProfileDto
    {
        [Required]
        public required string FirstName { get; set; }

        [Required] 
        public required string LastName { get; set; }

        [Required]
        public required string Email { get; set; }
        
        [Required]
        public required string PhoneNumber { get; set; }
    
        [Required]
        public DateOnly BirthDay { get; set; } = new DateOnly();
    
        [Required]
        public bool IsMale { get; set; }

        [Required]
        public required List<IFormFile> Profiles { get; set; }

        // รายการ Occupation IDs ที่ User มี (Many-to-Many)
        public List<int>? OccupationIds { get; set; }
    }
}
