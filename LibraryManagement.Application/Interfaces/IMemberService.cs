using LibraryManagement.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberDto>> GetAllMembersAsync();
        Task<MemberDto?> GetMemberByIdAsync(int id);
        Task<int> CreateMemberAsync(MemberCreateDto dto);
        Task UpdateMemberAsync(int id, MemberCreateDto dto);
        Task DeleteMemberAsync(int id);
        Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    }
}
