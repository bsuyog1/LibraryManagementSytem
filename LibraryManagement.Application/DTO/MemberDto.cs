using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.DTO
{
    public class MemberDto
    {
        public int MemberId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime JoinDate { get; set; }
        public DateTime? MembershipExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public List<string> Roles { get; set; } = new();
        public string? BranchName { get; set; }
        public string? MembershipTypeName { get; set; }
    }
}
