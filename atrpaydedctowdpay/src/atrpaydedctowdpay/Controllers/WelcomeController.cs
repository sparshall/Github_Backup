using System;
using System.Net;
using atrpaydedctowdpay.Options;
using Microsoft.AspNetCore.Mvc;

namespace atrpaydedctowdpay.Controllers
{
    [ApiVersion("1.0")]
    [Route("/")]
    [ApiController]
    public class WelcomeController : ControllerBase
    {
        private readonly AuthOptions _authOptions;

        public WelcomeController(AuthOptions authOptions)
        {
            _authOptions = authOptions;
        }

        // GET /
        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet]
        public ContentResult Index()
        {
            var message = @$"<html>
                                <body><br/>
                                    <div><h2>{_authOptions.ProtectedResourceName}</h2>
                                    Current System Time : {DateTime.Now:g}<br/>
                                    UTC Time : {DateTime.UtcNow:g}</div>
                                    <br/>
                                    <div><h3>This DRA provides the following endpoints:</h3><dl>
                                        <dt><a href='/api/DRA1/Help' title='Help'>Help</a></dt>
                                        <dd>Displays task status or correlation ID depending on the task running state. (Click link to see details)</dd></dl><div>
    `                                   <div><b>The following endpoints require authorization and are accessed via Swagger UI, Postman or DRA Console application.</b><dl>
                                        <dt><a href='/swagger' title='Swagger UI'>RunTask</a></dt>
                                        <dd>Executes the functionality of this DRA as a multi-threaded application with task tracking by correlation ID.</dd>
                                        <dt><a href='/swagger' title='Swagger UI'>Status</a></dt>
                                        <dd>Displays the current run status of the task as well as any error messages and completion events.</dd>
                                        <dt><a href='/swagger' title='Swagger UI'>Log</a></dt>
                                        <dd>Displays last 100 lines of logger details.</dd></dl>
</dl></div>
                                    <div><a href='/swagger' title='Swagger UI'>Open API Documentation</a></div>
                                </body>
                            </html>";

            return new ContentResult
            {
                ContentType = "text/html",
                StatusCode = (int)HttpStatusCode.OK,
                Content = message
            };
        }
    }
}
