using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace BuildingBlocks.Web.Auth;

public static class AuthenticationExtensions
{
    /// <summary>JWT Bearer : clé symétrique en développement, sinon autorité OpenID Connect (Identité).</summary>
    public static IServiceCollection AddEcoleAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(AuthOptions.SectionName);
        services.Configure<AuthOptions>(section);
        var settings = section.Get<AuthOptions>() ?? new AuthOptions();

        services.AddSingleton<DevTokenIssuer>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.Authority = string.IsNullOrWhiteSpace(settings.DevSigningKey) ? settings.Authority : null;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = settings.Issuer,
                    ValidAudience = settings.Audience,
                    NameClaimType = EcoleClaims.Name,
                    RoleClaimType = EcoleClaims.Role,
                    ValidateIssuerSigningKey = true,
                };

                if (!string.IsNullOrWhiteSpace(settings.DevSigningKey))
                {
                    options.TokenValidationParameters.IssuerSigningKey = DevTokenIssuer.CreateKey(settings.DevSigningKey);
                }
            });

        services.AddAuthorization();
        return services;
    }
}
