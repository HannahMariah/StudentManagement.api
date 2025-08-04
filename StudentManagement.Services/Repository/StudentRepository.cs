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
    public class StudentRepository: IStudentRepository
    {
        private readonly ApplicationDB _context;

        public StudentRepository(ApplicationDB context)
        {
            _context = context;
        }

        public async Task<Student> CreateStudentAsync(StudentDto dto)
        {
            var student = new Student
            {
                UserId = dto.UserId,
                FullName = dto.FullName,
                Address = dto.Address,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                PhoneNumber = dto.PhoneNumber
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student> UpdateStudentAsync(StudentDto dto)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == dto.StudentId);
            if (student == null) throw new Exception("Student not found");

            student.FullName = dto.FullName;
            student.Address = dto.Address;
            student.DateOfBirth = dto.DateOfBirth;
            student.Gender = dto.Gender;
            student.PhoneNumber = dto.PhoneNumber;

            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student?> GetStudentByUserIdAsync(string userId)
        {
            return await _context.Students
                .Include(s => s.User)
                .FirstOrDefaultAsync(s => s.UserId == userId);
        }

        public async Task<(List<Student> Students, int TotalCount)> GetAllStudentsAsync(int pageNumber, int pageSize)
        {
            var query = _context.Students.Include(s => s.User);

            var totalCount = await query.CountAsync();
            var students = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (students, totalCount);
        }



        public async Task<string> RegisterCourse(ApplicationRequestDto request)
        {
            var existing = await _context.Applications
                .FirstOrDefaultAsync(a => a.StudentId == request.StudentId && a.CourseId == request.CourseId);

            if (existing != null)
                return "You have already applied for this course.";

            var pendingStatus = await _context.ApplicationStatuses
                .FirstOrDefaultAsync(s => s.StatusName == "Pending");

            if (pendingStatus == null)
                return "Status 'Pending' not found.";

            var application = new Application
            {
                StudentId = request.StudentId,
                CourseId = request.CourseId,
                ApplicationDate = DateTime.UtcNow,
                StatusId = pendingStatus.StatusId
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            return "Application submitted successfully.";
        }


        public async Task<IEnumerable<RegisteredCourseDto>> GetRegisteredCoursesByStudentId(int studentId)
        {
            return await _context.Applications
                .Where(a => a.StudentId == studentId)
                .Include(a => a.Course)
                .Select(a => new RegisteredCourseDto
                {
                    CourseId = a.CourseId,
                    CourseName = a.Course.CourseName,
                    Status = a.Status.StatusName
                })
                .ToListAsync();
        }


    }
}
