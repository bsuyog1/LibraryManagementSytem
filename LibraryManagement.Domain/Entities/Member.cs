using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Domain.Entities
{
    public class Member
    {
        public int MemberId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        public int BranchId { get; set; }
        public Branch? Branch { get; set; }
        public int MembershipTypeId { get; set; }
        public MembershipType? MembershipType { get; set; }
        public int Roles { get; set; } 
        public DateTime? MembershipExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string? ProfileImagePath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
