using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Todolist.Web.Domain;

namespace Todolist.Web.Security;

public static class JwtAuthenticationExtensions
{
    public static IServiceCollection AddTodoAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
            {
                var settings = jwtOptions.Value;
                var signingKey = Convert.FromBase64String(settings.SigningKey);
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(signingKey),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = "role",
                    NameClaimType = JwtRegisteredClaimNames.Sub
                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (!context.Request.Path.StartsWithSegments("/api"))
                        {
                            context.Token = context.Request.Cookies[JwtTokenService.CookieName];
                        }

                        return Task.CompletedTask;
                    },
                    OnChallenge = async context =>
                    {
                        if (context.Request.Path.StartsWithSegments("/api"))
                        {
                            context.HandleResponse();
                            await TodoAuthorizationResultHandler.WriteUnauthorizedAsync(
                                context.Response);
                        }
                        else
                        {
                            context.HandleResponse();
                            context.Response.Redirect("/Account/Login?expired=true");
                        }
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("MemberOnly", policy =>
                policy.RequireAuthenticatedUser().RequireClaim(JwtRegisteredClaimNames.Sub)
                    .RequireRole(nameof(UserRole.Member)));
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireAuthenticatedUser().RequireClaim(JwtRegisteredClaimNames.Sub)
                    .RequireRole(nameof(UserRole.Admin)));
        });
        services.AddSingleton<IAuthorizationMiddlewareResultHandler, TodoAuthorizationResultHandler>();
        return services;
    }
}

public sealed class TodoAuthorizationResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public Task HandleAsync(RequestDelegate next, HttpContext context,
        AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        if (context.Request.Path.StartsWithSegments("/api") && authorizeResult.Forbidden)
        {
            return WriteUnauthorizedAsync(context.Response);
        }

        return _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }

    public static Task WriteUnauthorizedAsync(HttpResponse response)
    {
        response.StatusCode = StatusCodes.Status401Unauthorized;
        response.Headers.WWWAuthenticate = "Bearer";
        return response.WriteAsJsonAsync(new
        {
            code = "unauthorized",
            message = "需要有效的 Bearer Token。"
        });
    }
}
