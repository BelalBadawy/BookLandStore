using BookLand.Application.Dtos.JWT;
using BookLand.Infrastructure.Identity.Constants;
using Microsoft.AspNetCore.Authorization;

namespace BookLand.Infrastructure.Identity.Permissions
{
    //public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    //{
    //    private readonly IConfiguration _configuration;

    //    public PermissionAuthorizationHandler(IConfiguration configuration)
    //    {
    //        _configuration = configuration;
    //    }
    //    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    //    {


    //        if (context.User != null && context.User.Claims != null && context.User.Claims.Any())
    //        {
    //            var jwtSettings = _configuration
    //                .GetSection("JwtConfiguration")
    //                .Get<JwtConfiguration>();

    //            var hasPermission = context.User.Claims.Any(c =>
    //                c.Type == AppClaim.Permission &&
    //                c.Value == requirement.Permission &&
    //                c.Issuer == jwtSettings.Issuer);

    //            if (hasPermission)
    //            {
    //                context.Succeed(requirement);
    //            }
    //        }

    //        // You can optionally leave this or omit it
    //        await Task.CompletedTask;

    //    }
    //}


    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IConfiguration _configuration;

        public PermissionAuthorizationHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            if (context.User?.Claims == null || !context.User.Claims.Any())
            {
                await Task.CompletedTask;
                return;
            }

            var jwtSettings = _configuration
                .GetSection("JwtConfiguration")
                .Get<JwtConfiguration>();

            // Helper method to check a single permission
            bool HasPermission(string permissionValue)
            {
                return context.User.Claims.Any(c =>
                    c.Type == AppClaim.Permission &&
                    c.Value == permissionValue &&
                    c.Issuer == jwtSettings.Issuer);
            }

            bool isAuthorized;

            // Logic based on the operator
            if (requirement.Operator == PermissionOperator.All)
            {
                // AND logic: User must have ALL permissions listed
                isAuthorized = requirement.Permissions.All(HasPermission);
            }
            else
            {
                // OR logic: User must have AT LEAST ONE permission listed
                isAuthorized = requirement.Permissions.Any(HasPermission);
            }

            if (isAuthorized)
            {
                context.Succeed(requirement);
            }

            await Task.CompletedTask;
        }
    }
}
