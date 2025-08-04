using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentManagement.Entity.Dto;
using StudentManagement.Entity.Models;

namespace StudentManagement.Services.Repository
{
    public interface IStudentRepository
    {
        Task<Student> CreateStudentAsync(StudentDto dto);
        Task<Student> UpdateStudentAsync(StudentDto dto);
        Task<Student?> GetStudentByUserIdAsync(string userId);
        Task<(List<Student> Students, int TotalCount)> GetAllStudentsAsync(int pageNumber, int pageSize);

        Task<string> RegisterCourse(ApplicationRequestDto request);
        Task<IEnumerable<RegisteredCourseDto>> GetRegisteredCoursesByStudentId(int studentId);


    }
}
