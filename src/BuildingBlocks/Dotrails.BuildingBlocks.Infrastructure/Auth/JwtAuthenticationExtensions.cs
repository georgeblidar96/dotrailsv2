using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Dotrails.BuildingBlocks.Infrastructure.Auth;

public static class JwtAuthenticationExtensions
{
    public static IServiceCollection AddDotrailsJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = jwtOptions.RequireHttpsMetadata;

                if (!string.IsNullOrWhiteSpace(jwtOptions.Authority))
                {
                    // Phase 2: Keycloak / external OIDC provider path
                    options.Authority = jwtOptions.Authority;
                    options.Audience = jwtOptions.Audience;
                }
                else
                {
                    // Phase 1: ASP.NET Core Identity + symmetric JWT path
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.FromSeconds(30)
                    };
                }

                // Allow SignalR WebSocket clients to pass access_token via query string
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken;
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy("CustomerOnly", policy => policy.RequireRole("CUSTOMER"))
            .AddPolicy("AdminOnly", policy => policy.RequireRole("SUPER_ADMIN", "DISPATCHER", "FLEET_MANAGER", "CONTENT_EDITOR", "SUPPORT"))
            .AddPolicy("DispatcherOrAdmin", policy => policy.RequireRole("SUPER_ADMIN", "DISPATCHER"))
            .AddPolicy("FleetOrAdmin", policy => policy.RequireRole("SUPER_ADMIN", "FLEET_MANAGER"));

        return services;
    }
}
