using BookLand.Infrastructure.Identity.Permissions;

namespace BookLand.API.Extensions
{
    public static class AuthorizationExtensions
    {
        public static TBuilder RequirePermissions<TBuilder>(
            this TBuilder builder,
            PermissionOperator operatorType,
            params string[] permissions)
            where TBuilder : IEndpointConventionBuilder
        {
            // Add a policy that requires our custom Requirement
            return builder.RequireAuthorization(policy =>
            {
                policy.AddRequirements(new PermissionRequirement(operatorType, permissions));
            });
        }
    }
}
