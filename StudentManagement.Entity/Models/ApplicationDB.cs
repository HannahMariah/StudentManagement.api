using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace StudentManagement.Entity.Models
{
    public class ApplicationDB: IdentityDbContext
    {
        public ApplicationDB(DbContextOptions<ApplicationDB> options): base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<ApplicationStatus> ApplicationStatuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationStatus>().HasData(
                new ApplicationStatus { StatusId = 1, StatusName = "Pending" },
                new ApplicationStatus { StatusId = 2, StatusName = "Approved" },
                new ApplicationStatus { StatusId = 3, StatusName = "Rejected" }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, CourseName = "Bachelor of Computer Applications", Description = "An undergraduate course focusing on computer science and software development.", DurationInMonths = 36 },
                new Course { CourseId = 2, CourseName = "Bachelor of Business Administration", Description = "Covers business principles, management, and organizational behavior.", DurationInMonths = 36 },
                new Course { CourseId = 3, CourseName = "Bachelor of Arts in English", Description = "Focuses on literature, writing, and communication skills.", DurationInMonths = 36 },
                new Course { CourseId = 4, CourseName = "Master of Science in Computer Science", Description = "Advanced topics in programming, AI, and system architecture.", DurationInMonths = 24 },
                new Course { CourseId = 5, CourseName = "Diploma in Graphic Design", Description = "Covers fundamentals of design, tools, and multimedia.", DurationInMonths = 12 }
            );


        }
    }
}
