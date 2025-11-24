using Microsoft.AspNetCore.Mvc;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            const string WELCOME_CONTENT = @"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.01 Transitional//EN"" ""http://www.w3.org/TR/html4/loose.dtd"">
                <html lang=""en"">
                <head>
                    <meta http-equiv=""content-type"" content=""text/html; charset=utf-8"">
                    <title>Mulesoft Sample</title>
                    <style type=""text/css"">
                        li {
                            line-height: 2;
                        }
                    </style>
                </head>
                <body>
                    <h2>Welcome! The links below can be used for testing:</h2>
                    <ul type=""disc""><li><a href =""/AcademicAffiliate"">Academic Affiliates To Database (GET)</a></li>
                    <li>Academic Units To Database (POST)<ul><li>See <a href=""https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/src/EA.Mulesoft/Models/AcademicUnitRequestOptions.cs"" target=""_blank"">AcademicUnitRequestOptions</a></li></ul></li>
                    <li>Gifts to Database (POST)<ul><li>See <a href=""https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/src/EA.Mulesoft/Models/Domain/Financial/Gift.cs"" target=""_blank"">Gift</a></li></ul></li>
                    <li>ISD Inbound (POST)<ul><li>See <a href=""https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/src/EA.Mulesoft/Models/InternalServiceDeliveryInbound.cs"" target=""_blank"">InternalServiceDeliveryInbound</a></li></ul></li>
                    <li>ISD Outbound To Database (POST)<ul><li>See <a href=""https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/src/EA.Mulesoft/Models/IsdOutboundRequestOptions.cs"" target=""_blank"">IsdOutboundRequestOptions</a></li></ul></li>
                    <li>Journals To Database (POST)<ul><li>See <a href=""https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/src/EA.Mulesoft/Models/JournalRequestOptions.cs"" target=""_blank"">JournalRequestOptions</a></li></ul></li>
                    <li><a href=""/Location/buildings"">Location:Buildings (GET)</a><ul><li><a href=""/Location/buildings?includeHierarchy=true"">Location:Buildings with hierarchy (GET)</a></li></ul></li>
                    <li><a href=""/Location/floors"">Location:Floors (GET)</a></li>
                    <li><a href=""/Location/rooms"">Location:Rooms (GET)</a></li>
                    <li><a href=""/Organization/hierarchies"">Organization:Hierarchies (GET)</a></li>
                    <li><a href=""/Person/ids?count=100&page=1"">Person:IDs (GET)</a></li>
                    <li><a href=""/Person/ids/Test429Response"">Person:IDs Test 429 Capacity Throttle with 2000 requests (GET)</a></li>
                    <li>Students (POST)<ul><li>See <a href=""https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/src/EA.Mulesoft/Models/StudentRequestOptions.cs"" target=""_blank"">StudentRequestOptions</a></li></ul></li>
                    <li>Suppliers (POST)<ul><li>See <a href=""https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/src/EA.Mulesoft/Models/SupplierRequestOptions.cs"" target=""_blank"">SupplierRequestOptions</a></li></ul></li>
                    <li><a href=""/Supplier/SU001015"">Supplier By Id (GET)</a></li>
                    <li><a href=""/Worker"">Workers (GET)</a></li>
                    <li>Workers To Database (POST)<ul><li>See <a href=""https://bitbucket.wustl.edu/projects/EAARC/repos/ea.mulesoft/browse/src/EA.Mulesoft/Models/WorkerRequestOptions.cs"" target=""_blank"">WorkerRequestOptions</a></li></ul></li>
                    </ul>
                </body></html>";

            return Content(WELCOME_CONTENT, new Microsoft.Net.Http.Headers.MediaTypeHeaderValue("text/html"));
        }
    }
}
