using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TechJobs.Domain.Entities;
using TechJobs.Models;

namespace TechJobs.Infrastructure.Data
{
   public class TechJobsDbContext : DbContext
   {
      public TechJobsDbContext(DbContextOptions<TechJobsDbContext> options) : base(options)
      {
      }

      public virtual DbSet<Role> Roles { get; set; }
      public virtual DbSet<User> Users { get; set; }

      public virtual DbSet<Gender> Genders { get; set; }
      public virtual DbSet<Nationality> Nationalities { get; set; }
      public virtual DbSet<Religion> Religions { get; set; }

      public virtual DbSet<Blog> Blogs { get; set; }
      public virtual DbSet<BlogVideo> BlogVideos { get; set; }
      public virtual DbSet<Course> Courses { get; set; }
      public virtual DbSet<Review> Reviews { get; set; }




      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
         base.OnModelCreating(modelBuilder);

         #region 1286265_Sayeed

         modelBuilder.Entity<Role>(entity =>
         {
            entity.HasKey(r => r.RoleId);
            entity.Property(r => r.RoleName)
                     .IsRequired()
                     .HasMaxLength(50);
         });
         modelBuilder.Entity<User>()
           .HasOne(u => u.Role)
           .WithMany(r => r.Users)
           .HasForeignKey(u => u.RoleId)
           .OnDelete(DeleteBehavior.Restrict);

         modelBuilder.Entity<Blog>(b =>
         {
            b.HasKey(x => x.BlogID);

            b.Property(x => x.Title)
             .IsRequired()
             .HasMaxLength(255);

            b.Property(x => x.Content)
             .IsRequired();

             b.HasOne(x => x.User)
              .WithMany(u => u.Blogs)
              .HasForeignKey(x => x.UserID)
              .OnDelete(DeleteBehavior.Restrict);
         });
         modelBuilder.Entity<BlogVideo>(v =>
         {
            v.HasKey(x => x.BlogVideoID);

            v.Property(x => x.VideoUrl)
             .IsRequired()
             .HasMaxLength(500);

            v.Property(x => x.Caption)
             .HasMaxLength(255);

            v.HasOne(x => x.Blog)
             .WithMany(b => b.BlogVideos)
             .HasForeignKey(x => x.BlogID)
             .OnDelete(DeleteBehavior.Cascade);
         });
         modelBuilder.Entity<Review>(r =>
         {
            r.HasKey(x => x.ReviewID);

            r.HasOne(x => x.User)
             .WithMany(u => u.Reviews)
             .HasForeignKey(x => x.UserID)
             .OnDelete(DeleteBehavior.Restrict);

            r.HasOne(x => x.Course)
             .WithMany(c => c.Reviews)
             .HasForeignKey(x => x.CourseID)
             .OnDelete(DeleteBehavior.Restrict);

            r.Property(x => x.Rating)
             .IsRequired();

            r.Property(x => x.ReviewText)
             .HasMaxLength(350);
         });
         modelBuilder.Entity<Course>(c =>
         {
            c.HasKey(x => x.CourseId);

            c.Property(x => x.CourseTitle)
             .IsRequired()
             .HasMaxLength(200);

            c.Property(x => x.CourseDescription)
             .HasMaxLength(1000);

            c.HasMany(x => x.Reviews)
             .WithOne(r => r.Course)              
             .HasForeignKey(r => r.CourseID) 
             .OnDelete(DeleteBehavior.Restrict);   
         });

         modelBuilder.Entity<Role>().HasData(
             new Role { RoleId = 1, RoleName = "JobSeeker" },
             new Role { RoleId = 2, RoleName = "Employer" },
             new Role { RoleId = 3, RoleName = "Admin" }
         );
         modelBuilder.Entity<User>().HasData(
             new User
             {
                UserId = 1,
                FirstName = "Hamidur",
                LastName = "Rahamn",
                Email = "hamid@gmail.com",
                PasswordHash = "aXImU1SnXoL9sDvlAKLJccIrx5YzO59nAKK0RQnx1uN+uEN0dRmAf0Ipg1aQ/4OH5xZSUvn4rhIJ4HkOEOZNHw==",
                Phone = "01634567890",
                RoleId = 1,
                CreatedAt = DateTime.Now
             },
             new User
             {
                UserId = 2,
                FirstName = "Jahid",
                LastName = "Hasan",
                Email = "Hasan@yahoo.com",
                PasswordHash = "Isll4zB1PN3UTTfDrHcYek+gCE2e5whxNZaG7uB6gwJCHXrFu5F/2lw93zspDaogGRO4vWqoi/Y5eAmBGJZIXg==",
                Phone = "01987654321",
                RoleId = 2,
                CreatedAt = DateTime.Now
             },
             new User
             {
                UserId = 3,
                FirstName = "Hakimuzzaman",
                LastName = "Khan",
                Email = "hakim@gmail.com",
                PasswordHash = "LG+88FKj8nkFYOtg8cc9o0TcQknX2zZ0ahOmqtNEC+j+0O+gt1lgZbL3kZloE/N+Y2d3Ve54o3RAY5RvIayP9w==",
                Phone = "01789654135",
                RoleId = 3,
                CreatedAt = DateTime.Now
             }
         );
         modelBuilder.Entity<Gender>().HasData(
             new Gender { GenderId = 1, GenderName = "Male" },
             new Gender { GenderId = 2, GenderName = "Female" },
             new Gender { GenderId = 3, GenderName = "Other" }
         );
         modelBuilder.Entity<Religion>().HasData(
             new Religion { ReligionId = 1, ReligionName = "Islam" },
             new Religion { ReligionId = 2, ReligionName = "Hinduism" },
             new Religion { ReligionId = 3, ReligionName = "Buddhism" },
             new Religion { ReligionId = 4, ReligionName = "Christianity" },
             new Religion { ReligionId = 5, ReligionName = "Other" }
         );
         modelBuilder.Entity<Nationality>().HasData(
             new Nationality { NationalityId = 1, NationalityName = "Bangladesh" },
             new Nationality { NationalityId = 2, NationalityName = "India" },
             new Nationality { NationalityId = 3, NationalityName = "Pakistan" },
             new Nationality { NationalityId = 4, NationalityName = "Nepal" },
             new Nationality { NationalityId = 5, NationalityName = "Sri Lanka" },
             new Nationality { NationalityId = 6, NationalityName = "Bhutan" },
             new Nationality { NationalityId = 7, NationalityName = "Maldives" },
             new Nationality { NationalityId = 8, NationalityName = "Afghanistan" }
         );
         modelBuilder.Entity<Review>().HasData(
        new Review
        {
           ReviewID = 1,
           UserID = 1,
           CourseID = 1,
           Rating = 5,
           ReviewText = "Excellent course, learned a ton!",
           CreatedAt = DateTime.Parse("2025-05-05")
        },
        new Review
        {
           ReviewID = 2,
           UserID = 2,
           CourseID = 1,
           Rating = 4,
           ReviewText = "Great content, but could use more examples.",
           CreatedAt = DateTime.Parse("2025-05-05")
        },
        new Review
        {
           ReviewID = 3,
           UserID = 3,
           CourseID = 2,
           Rating = 3,
           ReviewText = "Good introduction, but a bit fast-paced.",
           CreatedAt = DateTime.Parse("2025-05-05")
        }
    );
         modelBuilder.Entity<Course>().HasData(
        new Course
        {
           CourseId = 1,
           CourseTitle = "Getting Started with EF Core",
           CourseDescription = "Learn the basics of Entity Framework Core, from models to migrations."
        },
        new Course
        {
           CourseId = 2,
           CourseTitle = "Building REST APIs in ASP.NET Core",
           CourseDescription = "Deep dive into controllers, routing, model binding, and authentication."
        }
    );
         modelBuilder.Entity<Blog>().HasData(
            new Blog
            {
               BlogID = 1,
               Title = "Introducing Our New Product",
               Content = "Today we’re thrilled to announce our latest product..."
                           + " It ships with a host of new features.",
               UserID = 1, 
               CreatedAt = DateTime.Parse("2025-06-05")
            },
            new Blog
            {
               BlogID = 2,
               Title = "EF Core Performance Tips",
               Content = "In this post we explore ways to speed up your EF Core queries..."
                           + " covering AsNoTracking, batching, and compiled queries.",
               UserID = 2, 
               CreatedAt = DateTime.Parse("2025-05-05")
            }
          );
         modelBuilder.Entity<BlogVideo>().HasData(
            new BlogVideo
            {
               BlogVideoID = 1,
               BlogID = 1,
               VideoUrl = "https://youtu.be/efcore",
               Caption = "Official Product Launch Demo"
            },
            new BlogVideo
            {
               BlogVideoID = 2,
               BlogID = 1,
               VideoUrl = "https://youtu.be/asp-dotnetcore-mvc",
               Caption = "Product Q&A Session"
            },
            new BlogVideo
            {
               BlogVideoID = 3,
               BlogID = 2,
               VideoUrl = "https://youtu.be/efcore-web-api",
               Caption = "EF Core Performance Deep Dive"
            }
          );
         modelBuilder.Entity<MaritalStatus>().HasData(
            new MaritalStatus { MaritalStatusId = 1, MaritalStatusName = "Single" },
            new MaritalStatus { MaritalStatusId = 2, MaritalStatusName = "Married" }
            );

         #endregion





      }

   }
}
