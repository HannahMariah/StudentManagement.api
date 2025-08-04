using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentManagement.Entity.Dto;
using StudentManagement.Entity.Models;

namespace StudentManagement.Services.Repository
{
    public interface ICourseRepository
    {
        Task<List<Course>> GetAllCoursesAsync();
        Task<Course> AddCourseAsync(CourseDto dto);
        Task<Course> EditCourseAsync(CourseDto dto);
    }
}
