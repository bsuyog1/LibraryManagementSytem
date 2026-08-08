using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Domain.Enums
{
    [Flags]
    public enum MemberRole
    {
        None = 0,
        Member = 1,       // 00001
        Volunteer = 2,    // 00010
        Librarian = 4,   // 00100
        Admin = 8,       // 01000
        Trustee = 16     // 10000
    }
}
