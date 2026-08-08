using LibraryManagement.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Interfaces
{
    public interface IMemberDapperRepository
    {
        Task<MemberDto?> GetMemberDetailsByIdAsync(int memberId);
        Task<IEnumerable<MemberDto>> GetAllMemberDetailsAsync();
        Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    }
}
