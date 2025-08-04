using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Entity.Dto;
using StudentManagement.Services.Repository;

namespace StudentManagement.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminRepository _repository;

        public AdminController(IAdminRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("PendingApplications")]
        public async Task<IActionResult> GetPendingApplications()
        {
            var applications = await _repository.GetPendingApplicationsAsync();
            return Ok(applications);
        }

        [HttpPost("UpdateApplicationStatus")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateStatusDto dto)
        {
            var result = await _repository.UpdateApplicationStatusAsync(dto);
            if (result == "Application not found." || result == "Invalid status.")
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("DashboardSummary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var data = await _repository.GetDashboardSummaryAsync();
            return Ok(data);
        }


        [HttpPost("filter")]
        public async Task<IActionResult> GetFilteredApplications([FromBody] ApplicationFilterDto filter)
        {
            if (filter == null)
            {
                return BadRequest("Invalid filter parameters.");
            }

            var result = await _repository.GetFilteredApplicationsAsync(filter);
            return Ok(result);
        }



    }
}
