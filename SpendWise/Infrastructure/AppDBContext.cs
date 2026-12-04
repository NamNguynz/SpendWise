using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using SpendWise.Backend.Models.Entities;

namespace SpendWise.Infrastructure
{
    public class AppDBContext : IdentityDbContext<AppUserEntity>
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<AppUserEntity> AppUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<AppUserEntity>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UserName).IsRequired().HasMaxLength(256);
                entity.Property(e => e.FullName).HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired();
            });
        }

    }
}
