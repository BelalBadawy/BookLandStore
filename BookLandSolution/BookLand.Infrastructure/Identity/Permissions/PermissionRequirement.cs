using Microsoft.AspNetCore.Authorization;

namespace BookLand.Infrastructure.Identity.Permissions
{
    //public class PermissionRequirement : IAuthorizationRequirement
    //{
    //    public string Permission { get; set; }
    //    public PermissionRequirement(string permission)
    //    {
    //        Permission = permission;
    //    }
    //}

    public enum PermissionOperator
    {
        Any, // Equivalent to OR
        All  // Equivalent to AND
    }

    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string[] Permissions { get; set; }
        public PermissionOperator Operator { get; set; }

        // Constructor for Single Permission (Backward compatible)
        public PermissionRequirement(string permission)
        {
            Permissions = new[] { permission };
            Operator = PermissionOperator.Any; // Single permission implies "Has this one"
        }

        // Constructor for Multiple Permissions
        public PermissionRequirement(PermissionOperator op, params string[] permissions)
        {
            Permissions = permissions;
            Operator = op;
        }
    }
}
