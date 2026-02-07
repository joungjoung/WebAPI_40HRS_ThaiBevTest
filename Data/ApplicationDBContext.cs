using Microsoft.EntityFrameworkCore;
using WebAPI_40HRS_ThaiBevTest.Entity;

namespace WebAPI_40HRS_ThaiBevTest.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) 
            : base(options)
        {
        }

        public DbSet<UserEntity> Users { get; set; }
        public DbSet<ProfileEntity> Profiles { get; set; }
        public DbSet<OccupationEntity> Occupations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // กำหนด Relationship: 1 User มีได้หลาย Profiles (One-to-Many)
            modelBuilder.Entity<UserEntity>()
                .HasMany(u => u.Profiles)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.IdUser)
                .OnDelete(DeleteBehavior.Cascade); // ลบ User จะลบ Profiles ที่เกี่ยวข้องด้วย

            // กำหนด Relationship: Many-to-Many ระหว่าง User และ Occupation
            modelBuilder.Entity<UserEntity>()
                .HasMany(u => u.Occupations)
                .WithMany(o => o.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserOccupation", // ชื่อ Junction Table
                    j => j.HasOne<OccupationEntity>()
                          .WithMany()
                          .HasForeignKey("OccupationId")
                          .OnDelete(DeleteBehavior.Cascade),
                    j => j.HasOne<UserEntity>()
                          .WithMany()
                          .HasForeignKey("UserId")
                          .OnDelete(DeleteBehavior.Cascade)
                );
        }
    }
}
