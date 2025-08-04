using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Entity.Dto;
using StudentManagement.Entity.Models;
using StudentManagement.Services.Repository;

namespace StudentManagement.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        public StudentController(IStudentRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("CreateProfile")]
        public async Task<ActionResult<Student>> CreateProfile([FromBody] StudentDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var student = await _repository.CreateStudentAsync(dto);
            return Ok(student);
        }

        [HttpPut("EditProfile")]
        public async Task<ActionResult<Student>> EditProfile([FromBody] StudentDto dto)
        {
            try
            {
                var student = await _repository.UpdateStudentAsync(dto);
                return Ok(student);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("GetProfile/{userId}")]
        public async Task<ActionResult<Student>> GetProfile(string userId)
        {
            var student = await _repository.GetStudentByUserIdAsync(userId);
            if (student == null)
                return NotFound("Student not found");

            return Ok(student);
        }

        [HttpGet("GetAllStudents")]
        public async Task<IActionResult> GetAllStudents([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (students, totalCount) = await _repository.GetAllStudentsAsync(pageNumber, pageSize);

            return Ok(new
            {
                students,
                totalCount
            });
        }



        [HttpPost("RegisterCourse")]
        public async Task<IActionResult> RegisterCourse([FromBody] ApplicationRequestDto request)
        {
            if (request == null || request.StudentId == 0 || request.CourseId == 0)
                return BadRequest(new { message = "Invalid data" });

            var response = await _repository.RegisterCourse(request);

            if (response.Contains("already") || response.Contains("not found"))
                return BadRequest(new { message = response });

            return Ok(new { message = response });
        }


        [HttpGet("RegisteredCourses/{studentId}")]
        public async Task<IActionResult> GetRegisteredCourses(int studentId)
        {
            var result = await _repository.GetRegisteredCoursesByStudentId(studentId);

            if (result == null || !result.Any())
                return NotFound("No registered courses found.");

            return Ok(result);
        }


    }
}
