using System.ComponentModel.DataAnnotations;

namespace WebAPI_40HRS_ThaiBevTest.Entity
{
    public class UserEntity
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public required string FirstName { get; set; }
        [Required]
        public required string LastName { get; set; }
        [Required]
        public required string Email { get; set; }
        [Required]
        public required string PhoneNumber { get; set; }
        [Required]
        public required DateOnly BirthDay { get; set; }
        [Required]
        public required bool IsMale { get; set; }

        // Navigation Property: 1 User มีได้หลาย Profiles
        public ICollection<ProfileEntity> Profiles { get; set; } = new List<ProfileEntity>();

        // Navigation Property: 1 User มีได้หลาย Occupations (Many-to-Many)
        public ICollection<OccupationEntity> Occupations { get; set; } = new List<OccupationEntity>();
    }
}
