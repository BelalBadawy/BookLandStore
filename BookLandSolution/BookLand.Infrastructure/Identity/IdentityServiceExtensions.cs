using BookLand.Application.Dtos.JWT;
using BookLand.Application.Dtos.Wrappers;
using BookLand.Application.Features.Roles;
using BookLand.Application.Features.Token;
using BookLand.Application.Features.Users;
using BookLand.Infrastructure.Identity.Constants;
using BookLand.Infrastructure.Identity.Models;
using BookLand.Infrastructure.Identity.Permissions;
using BookLand.Infrastructure.Identity.Services;
using BookLand.Infrastructure.Persistence.DbInitializers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace BookLand.Infrastructure.Identity
{
    internal static class IdentityServiceExtensions
    {
        internal static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration config)
        {
            return services
                .AddIdentity<ApplicationUser, ApplicationRole>(options =>
                {
                    // Configure password requirements
                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireNonAlphanumeric = true;

                    // Require unique email addresses
                    options.User.RequireUniqueEmail = true;
                    options.SignIn.RequireConfirmedEmail = true;

                    // Lockout settings
                    options.Lockout = new LockoutOptions
                    {
                        // How long the user will be locked out after exceeding failed attempts
                        DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15),

                        // Number of failed attempts before lockout
                        MaxFailedAccessAttempts = 5,

                        // Should new users also be subject to lockout?
                        AllowedForNewUsers = true
                    };

                })
                // Use Entity Framework Core for identity storage
                .AddEntityFrameworkStores<ApplicationDbContext>()
                // Add default token providers for password reset, email confirmation, etc.
                .AddDefaultTokenProviders()
                .Services
                .AddScoped<IUserService, UserService>()
                .AddScoped<IRoleService, RoleService>()
                .AddScoped<ITokenService, TokenService>()
                .AddScoped<CurrentUserMiddleware>()
                .AddScoped<ICurrentUserService, CurrentUserService>()
                .AddTransient<IdentityDbSeeder>()
                .Configure<JwtConfiguration>(config.GetSection("JwtConfiguration")); ;
        }

        internal static IApplicationBuilder UseCurrentUser(this IApplicationBuilder app)
        {
            return app.UseMiddleware<CurrentUserMiddleware>();
        }

        internal static IServiceCollection AddPermissions(this IServiceCollection services)
        {
            services
                .AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>()
                .AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
            return services;
        }

        internal static JwtConfiguration GetTokenSettings(this IServiceCollection services, IConfiguration config)
        {
            var tokenSettingsConfig = config.GetSection(nameof(JwtConfiguration));
            services.Configure<JwtConfiguration>(tokenSettingsConfig);

            return tokenSettingsConfig.Get<JwtConfiguration>();
        }

        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSettings = configuration
                .GetSection("JwtConfiguration")
                .Get<JwtConfiguration>();

            // It's good practice to ensure the settings are loaded correctly
            if (jwtSettings == null)
            {
                throw new InvalidOperationException("JwtConfiguration section is not configured in appsettings.json");
            }

            var key = Encoding.UTF8.GetBytes(jwtSettings.Secret);

            services
              .AddAuthentication(auth =>
              {
                  auth.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                  auth.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
              })
              .AddJwtBearer(bearer =>
              {
                  bearer.RequireHttpsMetadata = false;
                  bearer.SaveToken = true;
                  bearer.TokenValidationParameters = new TokenValidationParameters
                  {
                      ValidateIssuerSigningKey = true,
                      ValidateIssuer = true,
                      ValidateAudience = true,
                      ValidateLifetime = true,
                      ValidIssuer = jwtSettings.Issuer,
                      ValidAudience = jwtSettings.Audience,
                      RoleClaimType = ClaimTypes.Role,
                      ClockSkew = TimeSpan.Zero,
                      IssuerSigningKey = new SymmetricSecurityKey(key)
                  };

                  bearer.Events = new JwtBearerEvents
                  {
                      OnMessageReceived = context =>
                      {
                          // 🟢 Skip token validation if hitting the refresh-token endpoint
                          var path = context.HttpContext.Request.Path.Value ?? string.Empty;

                          // 🟢 Skip JWT validation for any request containing "refresh-token" in the path
                          if (path.Contains("refresh-token", StringComparison.OrdinalIgnoreCase))
                          {
                              context.NoResult();
                          }

                          return Task.CompletedTask;
                      },
                      OnAuthenticationFailed = context =>
                      {
                          if (context.Exception is SecurityTokenExpiredException)
                          {
                              context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                              context.Response.ContentType = "application/json";
                              var result = JsonSerializer.Serialize(
                                  ResponseWrapper.Fail(
                                      "The token has expired. Please log in again.",
                                      (int)HttpStatusCode.Unauthorized)
                              );
                              return context.Response.WriteAsync(result);
                          }
                          else if (context.Exception is ArgumentException && context.Exception.Message.Contains("IDX14100"))
                          {
                              context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                              context.Response.ContentType = "application/json";
                              var result = JsonSerializer.Serialize(
                                  ResponseWrapper.Fail(
                                      "The provided token format is invalid.",
                                      (int)HttpStatusCode.Unauthorized)
                              );
                              return context.Response.WriteAsync(result);
                          }
                          else if (context.Exception is SecurityTokenInvalidSignatureException)
                          {
                              context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                              context.Response.ContentType = "application/json";
                              var result = JsonSerializer.Serialize(
                                  ResponseWrapper.Fail(
                                      "The token signature is invalid.",
                                      (int)HttpStatusCode.Unauthorized)
                              );
                              return context.Response.WriteAsync(result);
                          }
                          else
                          {
                              context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                              context.Response.ContentType = "application/json";
                              var result = JsonSerializer.Serialize(
                                  ResponseWrapper.Fail(
                                      "You are not authorized to access this resource.",
                                      (int)HttpStatusCode.Unauthorized)
                              );
                              return context.Response.WriteAsync(result);
                          }
                      },
                      OnChallenge = context =>
                      {
                          context.HandleResponse();
                          if (!context.Response.HasStarted)
                          {
                              context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                              context.Response.ContentType = "application/json";
                              var result = JsonSerializer.Serialize(
                                  ResponseWrapper.Fail("You are not Authorized.", (int)HttpStatusCode.Unauthorized));
                              return context.Response.WriteAsync(result);
                          }

                          return Task.CompletedTask;
                      },
                      OnForbidden = context =>
                      {
                          context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                          context.Response.ContentType = "application/json";
                          var result = JsonSerializer.Serialize(
                              ResponseWrapper.Fail(
                                  "You are not authorized to access this resource.",
                                  (int)HttpStatusCode.Forbidden));
                          return context.Response.WriteAsync(result);
                      }
                  };
              });

            // Authorization policies based on permissions
            services.AddAuthorization(options =>
            {
                foreach (var prop in typeof(AppPermissions)
                    .GetNestedTypes()
                    .SelectMany(t => t.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)))
                {
                    var value = prop.GetValue(null)?.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        options.AddPolicy(value, policy =>
                            policy.RequireClaim(AppClaim.Permission, value));
                    }
                }
            });

            return services;
        }
    }
}
