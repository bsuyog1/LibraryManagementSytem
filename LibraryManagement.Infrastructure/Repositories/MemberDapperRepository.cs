using Dapper;
using LibraryManagement.Application.DTO;
using LibraryManagement.Application.Helpers;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Helpers;
using LibraryManagement.Infrastructure.Persistence;
using System.Data;

namespace LibraryManagement.Infrastructure.Repositories
{
    public class MemberDapperRepository : IMemberDapperRepository
    {
        private readonly DapperContext _context;

        public MemberDapperRepository(DapperContext context)
        {
            _context = context;
        }

        // GET MEMBER BY ID
        public async Task<MemberDto?> GetMemberDetailsByIdAsync(int memberId)
        {
            using var connection = _context.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("MemberId", memberId, DbType.Int32);

            var row = await connection.QueryFirstOrDefaultAsync<dynamic>(
                "usp_GetMemberDetailsById",
                parameters,
                commandType: CommandType.StoredProcedure);

            if (row == null)
                return null;

            return MapToDto(row);
        }

        // GET ALL MEMBERS
        public async Task<IEnumerable<MemberDto>> GetAllMemberDetailsAsync()
        {
            using var connection = _context.CreateConnection();

            var rows = await connection.QueryAsync<dynamic>(
                "usp_GetAllMemberDetails",
                commandType: CommandType.StoredProcedure);

            return rows.Select(MapToDto);
        }

        // GET DASHBOARD SUMMARY
        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            using var connection = _context.CreateConnection();

            using var multi = await connection.QueryMultipleAsync(
                "usp_GetDashboardSummary",
                commandType: CommandType.StoredProcedure);

            var summary =
                await multi.ReadFirstAsync<DashboardSummaryDto>();

            var byBranch =
                (await multi.ReadAsync<BranchCountDto>()).ToList();

            summary.MembersByBranch = byBranch;

            return summary;
        }

        // MAP DATABASE RESULT → DTO
        private static MemberDto MapToDto(dynamic row)
        {
            return new MemberDto
            {
                MemberId = row.MemberId,
                FirstName = row.FirstName,
                LastName = row.LastName,
                Email = row.Email,
                PhoneNumber = row.PhoneNumber,
                JoinDate = row.JoinDate,
                MembershipExpiryDate = row.MembershipExpiryDate,
                IsActive = row.IsActive,

                Roles = RoleHelper.GetRoleNames(
                    (int)row.Roles),

                BranchName = row.BranchName,
                MembershipTypeName = row.TypeName
            };
        }
    }
}