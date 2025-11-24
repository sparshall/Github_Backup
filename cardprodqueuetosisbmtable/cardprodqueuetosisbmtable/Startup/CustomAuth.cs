using System.Security.Claims;

namespace cardprodqueuetosisbmtable.Startup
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
                        {   // must go async!!!
                            await Task.Run(() =>
                            {
                                if (context == null || context.Principal == null) return;

                                var identity = context?.Principal?.Identities.SingleOrDefault();
                                if (identity == null) return;

                                var claims = context?.Principal?.Claims.ToList();
                                if (claims == null || claims.Count == 0) return;

                                foreach (var claim in claims)
                                {
                                    if (claim.Value.Contains("full_access"))
                                    {
                                        identity?.AddClaim(new Claim(ClaimTypes.Role, "full_access"));
                                        identity?.AddClaim(new Claim(ClaimTypes.Role, "read_only"));
                                    }
                                    if (claim.Value.Contains("read_only"))
                                    {
                                        identity?.AddClaim(new Claim(ClaimTypes.Role, "read_only"));
                                    }
                                }
                            });
                        }
                    };
                });

            return builder;
        }

    }
}