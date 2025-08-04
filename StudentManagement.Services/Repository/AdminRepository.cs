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
    public class AdminRepository:IAdminRepository
    {
        private readonly ApplicationDB _context;

        public AdminRepository(ApplicationDB context)
        {
            _context = context;
        }

        public async Task<List<PendingApplicationDto>> GetPendingApplicationsAsync()
        {
            return await _context.Applications
                .Include(a => a.Student)
                .Include(a => a.Course)
                .Where(a => a.Status.StatusName == "Pending")
                .Select(a => new PendingApplicationDto
                {
                    ApplicationId = a.ApplicationId,
                    StudentId = a.StudentId,
                    StudentName = a.Student.FullName,
                    CourseId = a.CourseId,
                    CourseName = a.Course.CourseName,
                })
                .ToListAsync();
        }

        public async Task<string> UpdateApplicationStatusAsync(UpdateStatusDto dto)
        {
            var app = await _context.Applications.FindAsync(dto.ApplicationId);
            if (app == null) return "Application not found";

            var status = await _context.ApplicationStatuses
                .FirstOrDefaultAsync(s => s.StatusName == dto.NewStatus);

            if (status == null) return "Invalid status";

            app.StatusId = status.StatusId;
            await _context.SaveChangesAsync();
            return "Status updated successfully";
        }


        public async Task<AdminDashboardDto> GetDashboardSummaryAsync()
        {
            var totalStudents = await _context.Students.CountAsync();
            var totalApplications = await _context.Applications.CountAsync();

            var approved = await _context.Applications.CountAsync(a => a.Status.StatusName == "Approved");
            var rejected = await _context.Applications.CountAsync(a => a.Status.StatusName == "Rejected");
            var pending = await _context.Applications.CountAsync(a => a.Status.StatusName == "Pending");

            return new AdminDashboardDto
            {
                TotalStudents = totalStudents,
                TotalApplications = totalApplications,
                ApprovedCount = approved,
                RejectedCount = rejected,
                PendingCount = pending
            };
        }


        public async Task<List<object>> GetFilteredApplicationsAsync(ApplicationFilterDto filter)
        {
            var query = _context.Applications
                .Include(a => a.Student)
                .Include(a => a.Course)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.StudentName))
            {
                query = query.Where(a => a.Student.FullName.Contains(filter.StudentName));
            }

            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(a => a.Status.StatusName == filter.Status);
            }

            if (filter.CourseId.HasValue)
            {
                query = query.Where(a => a.CourseId == filter.CourseId.Value);
            }

            return await query
                .Select(a => new
                {
                    a.ApplicationId,
                    StudentName = a.Student.FullName,
                    CourseName = a.Course.CourseName,
                    a.Status
                })
                .ToListAsync<object>();
        }


    }
}
