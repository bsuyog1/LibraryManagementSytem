using System;
using System.Collections.Generic;
using LibraryManagement.Domain.Enums;

namespace LibraryManagement.Domain.Helpers
{
    public static class RoleHelper
    {
        public static int AddRole(int currentRoles, MemberRole roleToAdd)
            => currentRoles | (int)roleToAdd;

        public static int RemoveRole(int currentRoles, MemberRole roleToRemove)
            => currentRoles & ~(int)roleToRemove;

        public static bool HasRole(int currentRoles, MemberRole roleToCheck)
            => (currentRoles & (int)roleToCheck) == (int)roleToCheck;

        public static List<string> GetRoleNames(int currentRoles)
        {
            var names = new List<string>();

            foreach (MemberRole role in Enum.GetValues(typeof(MemberRole)))
            {
                if (role != MemberRole.None && HasRole(currentRoles, role))
                {
                    names.Add(role.ToString());
                }
            }

            return names;
        }
    }
}