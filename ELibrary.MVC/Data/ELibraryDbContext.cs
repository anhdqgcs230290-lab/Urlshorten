using ELibrary.MVC.Common;
using ELibrary.MVC.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using UrlShortenMVC.Data.Entities;
using ELibrary.MVC.ViewModels;

namespace ELibrary.MVC.Data
{
    public class ELibraryDbContext : DbContext
    {
        //=== Constructor ===//
        public ELibraryDbContext(DbContextOptions<ELibraryDbContext> options) 
            : base(options)
        {
        }

        //=== DbSet cho từng entity (bảng Table trong Database) ===//
        public DbSet<Category> Categories { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Medium> Media { get; set; }
        public DbSet<UrlMapping> UrlMappings { get; set; }

        // Cấu hình khi khởi tạo DbContext
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured) // chỉ cấu hình nếu chưa được cấu hình ở Program.cs
            {
                //optionsBuilder.UseSqlServer("Server=.;Database=MyAppDb;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        // FLuent API: Cấu hình quan hệ, constraint, seed data...
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Đặt tên bảng cho entity Product
            //modelBuilder.Entity<Author>()
            //    .ToTable("Authors")
            //    .HasKey(p => p.Id);

            // Ràng buộc độ dài cho cột Name
            modelBuilder.Entity<Category>()
                .Property(p => p.Name)
                .HasMaxLength(MaxLengthConfig.TITLE)
                .IsRequired();
            modelBuilder.Entity<Category>()
                .Property(p => p.Description)
                .HasMaxLength(MaxLengthConfig.DESCRIPTION);

            modelBuilder.Entity<Author>()
                .Property(p => p.FullName)
                .HasMaxLength(MaxLengthConfig.FULL_NAME)
                .IsRequired();
            modelBuilder.Entity<Author>()
                .Property(p => p.Email)
                .HasMaxLength(MaxLengthConfig.EMAIL);
            modelBuilder.Entity<Author>()
                .Property(p => p.Phone)
                .HasMaxLength(MaxLengthConfig.PHONE);
            modelBuilder.Entity<Author>()
                .Property(p => p.Address)
                .HasMaxLength(MaxLengthConfig.ADDRESS);

            modelBuilder.Entity<Book>()
                .Property(p => p.Title)
                .HasMaxLength(MaxLengthConfig.TITLE)
                .IsRequired();
            modelBuilder.Entity<Book>()
                .Property(p => p.Summary)
                .HasMaxLength(MaxLengthConfig.DESCRIPTION);
            modelBuilder.Entity<Book>()
                .Property(p => p.Image)
                .HasMaxLength(MaxLengthConfig.FILE_NAME);

            // UrlShortener
            modelBuilder.Entity<UrlMapping>()
                .Property(p => p.OriginalUrl)
                .HasMaxLength(MaxLengthConfig.ORIGINAL_URL)
                .IsRequired();
            modelBuilder.Entity<UrlMapping>()
                .Property(p => p.ShortCode)
                .HasMaxLength(MaxLengthConfig.SHORT_CODE)
                .IsRequired();

            // Data Seeding dữ liệu mẫu
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Fiction", Position = 1 },
                new Category { Id = 2, Name = "Nonfiction", Position = 2 }
            );

            modelBuilder.Entity<Medium>(m =>
            {
                m.Property(p => p.Name)
                 .HasMaxLength(MaxLengthConfig.TITLE)
                 .IsRequired();
                m.Property(p => p.Description)
                 .HasMaxLength(MaxLengthConfig.DESCRIPTION);
                m.Property(p => p.FileName)
                 .HasMaxLength(MaxLengthConfig.FILE_NAME)
                 .IsRequired();
                m.Property(p => p.Extension)
                 .HasMaxLength(MaxLengthConfig.EXTENSION)
                 .IsRequired();
            });
        }
        //public DbSet<ELibrary.MVC.ViewModels.UrlVM> UrlVM { get; set; } = default!;
    }
}
