using ELibrary.MVC.Common;
using ELibrary.MVC.Data.Entities.Identities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ELibrary.MVC.Data
{
    public class ELibraryIdentityDbContext : IdentityDbContext<ELibraryUser, ELibraryRole, string>
    {
        public ELibraryIdentityDbContext(DbContextOptions<ELibraryIdentityDbContext> options)
            : base(options)
        {
        }

        // You can add your own DbSets here
        public DbSet<ELibraryUser> ELibraryUsers { get; set; }
        public DbSet<ELibraryRole> ELibraryRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Customize table names
            builder.Entity<ELibraryUser>(b =>
            {
                //b.ToTable("Users");
                b.Property(u => u.FullName).HasMaxLength(MaxLengthConfig.FULL_NAME);
                b.Property(u => u.Address).HasMaxLength(MaxLengthConfig.ADDRESS);
                b.Property(u => u.AvatarUrl).HasMaxLength(MaxLengthConfig.URL);

                b.ToTable(tb => tb.HasCheckConstraint(
                    "CK_User_MustBeOver18",
                    "[DateOfBirth] <= DATEADD(year, -18, GETDATE())"));
            });
            

            builder.Entity<ELibraryRole>(b =>
            {
                //b.ToTable("Roles");
                b.Property(r => r.Description).HasMaxLength(MaxLengthConfig.DESCRIPTION);
            });

            
        }

    }
}
