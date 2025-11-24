using System.Security.Claims;

namespace wdstutobmhubccureathdoor.Startup
{
    public static class CustomAuth
    {
        /// TODO: This needs a rewrite to match the DRA

        public static WebApplicationBuilder AddAuthentication(WebApplicationBuilder builder)
        {
            builder.Services.AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", options =>
                {
                    options.Authority = builder.Configuration.GetValue("AuthorityOptions:Authority", "");
                    options.TokenValidationParameters.ValidateAudience = false;
                    options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
                    {
                        OnTokenValidated = async context =>
                        {
                            var identity = context.Principal.Identities.SingleOrDefault();
                            List<Claim> claims = context.Principal.Claims.ToList();
                            foreach (var claim in claims)
                            {
                                if (claim.Value.Contains("full_access")) { identity.AddClaim(new Claim(ClaimTypes.Role, "full_access")); identity.AddClaim(new Claim(ClaimTypes.Role, "read_only")); };
                                if (claim.Value.Contains("read_only")) { identity.AddClaim(new Claim(ClaimTypes.Role, "read_only")); };
                            }
                        }
                    };
                });

            return builder;
        }

    }
}