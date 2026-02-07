using Microsoft.EntityFrameworkCore;
using WebAPI_40HRS_ThaiBevTest.Data;
using WebAPI_40HRS_ThaiBevTest.Dto;
using WebAPI_40HRS_ThaiBevTest.Entity;

namespace WebAPI_40HRS_ThaiBevTest.Services
{
    public class UserService
    {
        private readonly ApplicationDBContext _dbContext;

        public UserService(ApplicationDBContext dBContext) 
        {
            _dbContext = dBContext;
        }

        public async Task<int> AddNewUserFromAddprofiledto(AddProfileDto profileDto)
        {
            var newUser = new UserEntity
            {
                FirstName = profileDto.FirstName,
                LastName = profileDto.LastName,
                Email = profileDto.Email,
                PhoneNumber = profileDto.PhoneNumber,
                BirthDay = profileDto.BirthDay,
                IsMale = profileDto.IsMale
            };

            // เพิ่ม Occupations ให้กับ User (Many-to-Many)
            if (profileDto.OccupationIds != null && profileDto.OccupationIds.Count > 0)
            {
                var occupations = await _dbContext.Occupations
                    .Where(o => profileDto.OccupationIds.Contains(o.Id))
                    .ToListAsync();
                
                foreach (var occupation in occupations)
                {
                    newUser.Occupations.Add(occupation);
                }
            }

            // บันทึก User เข้า Database (รวม Occupations)
            _dbContext.Users.Add(newUser);
            await _dbContext.SaveChangesAsync();

            return newUser.Id;
        }

        public async Task<UserEntity?> GetUserById(int userId)
        {
            return await _dbContext.Users
                .Include(u => u.Profiles)
                .Include(u => u.Occupations)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<bool> DeleteUserById(int userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                return false;
            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        // จัดการ Occupation
        public async Task<List<OccupationResponseDto>> GetAllOccupations()
        {
            return await _dbContext.Occupations
                .Select(o => new OccupationResponseDto
                {
                    Id = o.Id,
                    Name = o.Name,
                    UserCount = o.Users.Count
                })
                .ToListAsync();
        }

        public async Task<(int occupationId, bool isNew)> CreateOccupation(string name)
        {
            // ตรวจสอบว่ามี Occupation ชื่อนี้อยู่แล้วหรือไม่ (case-insensitive)
            var existingOccupation = await _dbContext.Occupations
                .FirstOrDefaultAsync(o => o.Name.ToLower() == name.ToLower());

            if (existingOccupation != null)
            {
                // มีอยู่แล้ว คืน Id เดิม
                return (existingOccupation.Id, false);
            }

            // ยังไม่มี สร้างใหม่
            var occupation = new OccupationEntity
            {
                Name = name
            };

            _dbContext.Occupations.Add(occupation);
            await _dbContext.SaveChangesAsync();

            return (occupation.Id, true);
        }

        public async Task<OccupationEntity?> GetOccupationById(int occupationId)
        {
            return await _dbContext.Occupations
                .Include(o => o.Users)
                .FirstOrDefaultAsync(o => o.Id == occupationId);
        }

        public async Task<bool> DeleteOccupation(int occupationId)
        {
            var occupation = await _dbContext.Occupations.FindAsync(occupationId);
            if (occupation == null)
                return false;

            _dbContext.Occupations.Remove(occupation);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
