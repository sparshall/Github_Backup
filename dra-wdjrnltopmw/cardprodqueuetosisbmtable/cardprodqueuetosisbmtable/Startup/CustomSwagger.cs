using cardprodqueuetosisbmtable.OperationFilter;
using Microsoft.OpenApi.Models;

namespace cardprodqueuetosisbmtable.Startup
{
    public class CustomSwagger
    {
        public static WebApplicationBuilder AddSwaggerGen(WebApplicationBuilder builder)
        {
            builder.Services.AddSwaggerGen(c =>
            {
                var requiredScope = "ea-dra-prod.read_only";
                var securityDefinitionId = "oath2ClientCredentials";

                var securityScheme = new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = securityDefinitionId },
                    Type = SecuritySchemeType.OAuth2,
                    Scheme = "bearer",
                    BearerFormat = "JWT",

                    Flows = new OpenApiOAuthFlows
                    {
                        ClientCredentials = new OpenApiOAuthFlow
                        {
                            TokenUrl = new Uri($"{builder.Configuration.GetValue("AuthorityOptions:Authority", "https://is-login.wustl.edu")}/connect/token"),
                            Scopes = new Dictionary<string, string>
                        {
                            { "ea-dra-prod.read_only", "ea-dra-prod.read_only" },
                            { "ea-dra-prod.full_access", "ea-dra-prod.full_access"}
                        }
                        }
                    }
                };
                c.AddSecurityDefinition(securityDefinitionId, securityScheme);
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {securityScheme, new string[] { requiredScope }}
                    });

                c.SwaggerDoc("v1.1", new OpenApiInfo { Title = "cardprodqueuetosisbmtable", Version = "v1.1" });

                c.OperationFilter<CorrelationIdOperationFilter>();
                //c.OperationFilter<ForbiddenResponseOperationFilter>();
                //c.OperationFilter<UnauthorizedResponseOperationFilter>();

            });
            return builder;
        }

    }
}