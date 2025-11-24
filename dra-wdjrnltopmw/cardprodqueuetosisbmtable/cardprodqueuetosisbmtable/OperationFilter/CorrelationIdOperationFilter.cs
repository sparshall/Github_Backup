using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Any;

namespace cardprodqueuetosisbmtable.OperationFilter
{


    /// <summary>
    /// Adds a Swashbuckle <see cref="NonBodyParameter"/> to all operations with a description of the X-Correlation-ID
    /// HTTP header and a default GUID value.
    /// </summary>
    /// <seealso cref="IOperationFilter" />
    public class CorrelationIdOperationFilter : IOperationFilter
    {
        /// <summary>
        /// Applies the specified operation.
        /// </summary>
        /// <param name="operation">The operation.</param>
        /// <param name="context">The context.</param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (operation.Parameters == null)
            {
                operation.Parameters = new List<OpenApiParameter>();
            }

            operation.Parameters.Add(
                new()
                {

                    Example = new OpenApiString($"{Guid.NewGuid().ToString()}"),
                    AllowEmptyValue = false,
                    Description = "Used to uniquely identify the HTTP request. This ID is used to correlate the HTTP request between a client and server.",
                    In = ParameterLocation.Header,
                    Name = "X-Correlation-ID",
                    Required = false,


                }); 
        }

    }
}