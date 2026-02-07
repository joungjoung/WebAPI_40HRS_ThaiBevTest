using Microsoft.AspNetCore.Mvc;
using WebAPI_40HRS_ThaiBevTest.Dto;
using WebAPI_40HRS_ThaiBevTest.Services;

namespace WebAPI_40HRS_ThaiBevTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly FileStoreService _fileStoreService;

        public UsersController(
            UserService userService,
            FileStoreService fileStoreService)
        {
            _userService = userService;
            _fileStoreService = fileStoreService;
        }

        [HttpPost]
        public async Task<IActionResult> AddProfile([FromForm] AddProfileDto profileDto)
        {
            try
            {
                // 1. สร้าง User Entity จากข้อมูลที่ส่งมา พร้อม Occupations แล้วรับ Id ของ User ที่สร้างใหม่
                int userId = await _userService.AddNewUserFromAddprofiledto(profileDto);

                // 2. แปลงไฟล์เป็น Base64 และบันทึก Profiles
                await _fileStoreService.SaveFileBase64FromProfile(userId, profileDto);

                return Ok(new 
                { 
                    message = "User, occupations, and profiles saved successfully",
                    userId,
                    profileCount = profileDto.Profiles?.Count ?? 0,
                    occupationCount = profileDto.OccupationIds?.Count ?? 0
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userService.GetUserById(id);
            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var success = await _userService.DeleteUserById(id);
            if (!success)
                return NotFound(new { message = "User not found" });
            return Ok(new { message = "User deleted successfully" });
        }

        // Occupation Endpoints
        [HttpGet("occupations")]
        public async Task<IActionResult> GetOccupations()
        {
            var occupations = await _userService.GetAllOccupations();
            return Ok(occupations);
        }

        [HttpGet("occupations/{id}")]
        public async Task<IActionResult> GetOccupation(int id)
        {
            var occupation = await _userService.GetOccupationById(id);
            if (occupation == null)
                return NotFound(new { message = "Occupation not found" });

            return Ok(occupation);
        }

        [HttpPost("occupations")]
        public async Task<IActionResult> CreateOccupation([FromBody] CreateOccupationDto dto)
        {
            var (occupationId, isNew) = await _userService.CreateOccupation(dto.Name);
            
            if (isNew)
            {
                return Ok(new 
                { 
                    message = "Occupation created successfully", 
                    occupationId,
                    isNew = true
                });
            }
            else
            {
                return Ok(new 
                { 
                    message = "Occupation already exists", 
                    occupationId,
                    isNew = false
                });
            }
        }

        [HttpDelete("occupations/{id}")]
        public async Task<IActionResult> DeleteOccupation(int id)
        {
            var success = await _userService.DeleteOccupation(id);
            if (!success)
                return NotFound(new { message = "Occupation not found" });

            return Ok(new { message = "Occupation deleted successfully" });
        }
    }
}
