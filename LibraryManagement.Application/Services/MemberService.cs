using LibraryManagement.Application.DTO;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryManagement.Application.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMemberDapperRepository _dapperRepository;

        public MemberService(
            IMemberRepository memberRepository,
            IMemberDapperRepository dapperRepository)
        {
            _memberRepository = memberRepository;
            _dapperRepository = dapperRepository;
        }

        // GET: Get all members
        public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
        {
            return await _dapperRepository.GetAllMemberDetailsAsync();
        }

        // GET: Get member by ID
        public async Task<MemberDto?> GetMemberByIdAsync(int id)
        {
            return await _dapperRepository.GetMemberDetailsByIdAsync(id);
        }

        // POST: Create member
        public async Task<int> CreateMemberAsync(MemberCreateDto dto)
        {
            var member = new Member
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                DateOfBirth = dto.DateOfBirth,
                Gender = dto.Gender,
                Address = dto.Address,

                BranchId = dto.BranchId,
                MembershipTypeId = dto.MembershipTypeId,

                Roles = dto.Roles == 0
                    ? (int)MemberRole.Member
                    : dto.Roles,

                MembershipExpiryDate = dto.MembershipExpiryDate,

                JoinDate = DateTime.UtcNow,
                IsActive = true
            };

            await _memberRepository.AddAsync(member);

            return member.MemberId;
        }

        // PUT: Update member
        public async Task UpdateMemberAsync(int id, MemberCreateDto dto)
        {
            var member = await _memberRepository.GetByIdAsync(id);

            if (member == null)
            {
                throw new KeyNotFoundException(
                    $"Member with ID {id} not found.");
            }

            member.FirstName = dto.FirstName;
            member.LastName = dto.LastName;
            member.Email = dto.Email;
            member.PhoneNumber = dto.PhoneNumber;
            member.DateOfBirth = dto.DateOfBirth;
            member.Gender = dto.Gender;
            member.Address = dto.Address;

            member.BranchId = dto.BranchId;
            member.MembershipTypeId = dto.MembershipTypeId;

            member.Roles = dto.Roles == 0
                ? (int)MemberRole.Member
                : dto.Roles;

            member.MembershipExpiryDate = dto.MembershipExpiryDate;

            member.UpdatedAt = DateTime.UtcNow;

            await _memberRepository.UpdateAsync(member);
        }

        // DELETE: Delete member
        public async Task DeleteMemberAsync(int id)
        {
            await _memberRepository.DeleteAsync(id);
        }

        // GET: Dashboard summary
        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            return await _dapperRepository.GetDashboardSummaryAsync();
        }
    }
}