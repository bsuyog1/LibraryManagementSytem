using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.DTO
{
    public class BranchCountDto
    {
        public string BranchName { get; set; } = string.Empty;
        public int MemberCount { get; set; }
    }
}
