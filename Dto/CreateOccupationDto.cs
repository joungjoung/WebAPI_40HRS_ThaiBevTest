using System.ComponentModel.DataAnnotations;

namespace WebAPI_40HRS_ThaiBevTest.Dto
{
    public class CreateOccupationDto
    {
        [Required]
        public required string Name { get; set; }
    }
}
