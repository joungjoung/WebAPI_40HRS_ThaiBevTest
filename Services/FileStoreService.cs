using WebAPI_40HRS_ThaiBevTest.Data;
using WebAPI_40HRS_ThaiBevTest.Dto;
using WebAPI_40HRS_ThaiBevTest.Entity;

namespace WebAPI_40HRS_ThaiBevTest.Services
{
    public class FileStoreService
    {
        private readonly ApplicationDBContext _dbContext;
        
        public FileStoreService(
            ApplicationDBContext dBContext
        ) {
            _dbContext = dBContext;
        }

        public async Task<string> SaveFileBase64FromProfile(int userId, AddProfileDto profileDto)
        {
            if (profileDto.Profiles != null && profileDto.Profiles.Count > 0)
            {
                foreach (var file in profileDto.Profiles)
                {
                    // แปลง IFormFile เป็น Base64
                    string base64String;
                    using (var memoryStream = new MemoryStream())
                    {
                        await file.CopyToAsync(memoryStream);
                        byte[] fileBytes = memoryStream.ToArray();
                        base64String = Convert.ToBase64String(fileBytes);
                    }

                    // สร้าง Profile Entity
                    var profile = new ProfileEntity
                    {
                        IdUser = userId,
                        FileName = file.FileName,
                        FileData = base64String
                    };

                    _dbContext.Profiles.Add(profile);
                }

                // 5. บันทึก Profiles ทั้งหมดเข้า Database
                await _dbContext.SaveChangesAsync();
            }
            return "";
        }
    }
}
