using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Entity.Dto;
using StudentManagement.Entity.Models;
using StudentManagement.Services.Repository;

namespace StudentManagement.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseRepository _repository;

        public CourseController(ICourseRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("GetAllCourses")]
        public async Task<ActionResult<IEnumerable<Course>>> GetAllCourses()
        {
            var courses = await _repository.GetAllCoursesAsync();
            return Ok(courses);
        }

        [HttpPost("AddCourse")]
        public async Task<ActionResult<Course>> AddCourse([FromBody] CourseDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var newCourse = await _repository.AddCourseAsync(dto);
            return CreatedAtAction(nameof(GetAllCourses), new { id = newCourse.CourseId }, newCourse);
        }

        [HttpPut("EditCourse")]
        public async Task<ActionResult<Course>> EditCourse([FromBody] CourseDto dto)
        {
            try
            {
                var updated = await _repository.EditCourseAsync(dto);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
