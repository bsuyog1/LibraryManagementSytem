using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Domain.Entities
{
    public class MembershipType
    {
        public int MembershipTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public int LoanLimit { get; set; }
        public int LoanPeriodDays { get; set; }
    }
}
