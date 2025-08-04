using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Entity.Dto;
using StudentManagement.Entity.Models;

namespace StudentManagement.Services.Repository
{
    public class CourseRepository: ICourseRepository
    {
        private readonly ApplicationDB _context;

        public CourseRepository(ApplicationDB context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            return await _context.Courses.ToListAsync();
        }

        public async Task<Course> AddCourseAsync(CourseDto dto)
        {
            var course = new Course
            {
                CourseName = dto.CourseName,
                Description = dto.Description,
                DurationInMonths = dto.DurationInMonths
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<Course> EditCourseAsync(CourseDto dto)
        {
            var course = await _context.Courses.FindAsync(dto.CourseId);
            if (course == null)
            {
                throw new Exception("Course not found.");
            }

            course.CourseName = dto.CourseName;
            course.Description = dto.Description;
            course.DurationInMonths = dto.DurationInMonths;

            await _context.SaveChangesAsync();
            return course;
        }
    }
}
