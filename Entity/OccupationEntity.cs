using System.ComponentModel.DataAnnotations;

namespace WebAPI_40HRS_ThaiBevTest.Entity
{
    public class OccupationEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public required string Name { get; set; }

        // Navigation Property: 1 Occupation มีได้หลาย Users (Many-to-Many)
        public ICollection<UserEntity> Users { get; set; } = new List<UserEntity>();
    }
}
