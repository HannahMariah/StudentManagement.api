using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentManagement.Entity.Dto;

namespace StudentManagement.Services.Repository
{
    public interface IAdminRepository
    {
        Task<List<PendingApplicationDto>> GetPendingApplicationsAsync();
        Task<string> UpdateApplicationStatusAsync(UpdateStatusDto dto);
        public Task<AdminDashboardDto> GetDashboardSummaryAsync();
        Task<List<object>> GetFilteredApplicationsAsync(ApplicationFilterDto filter);

    }
}
