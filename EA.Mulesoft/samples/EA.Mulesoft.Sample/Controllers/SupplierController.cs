using System;
using System.Text;
using System.Threading.Tasks;
using EA.Mulesoft.Models;
using EA.Mulesoft.SampleProject.Data;
using Microsoft.AspNetCore.Mvc;

namespace EA.Mulesoft.SampleProject.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly IntDbContext _sampleContext;
        private readonly ISupplierProvider _supplierProvider;
        private readonly SupplierRequestOptions _supplierRequestOptions;

        public SupplierController(ISupplierProvider supplierProvider, IntDbContext sampleContext)
        {
            _sampleContext = sampleContext;
            _supplierProvider = supplierProvider;
            _supplierProvider.SetCorrelationId(Guid.NewGuid().ToString());
            _supplierRequestOptions = new SupplierRequestOptions
            {
                Page = 1,
                Count = 20,
            };
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(string id)
        {
            var supplier = await _supplierProvider.GetSupplierBySupplierIdAsync(id);

            return Ok(supplier);
        }

        [HttpPost("payments")]
        public async Task<IActionResult> GetPayments([FromBody] SupplierPaymentRequestOptions options)
        {
            var recordsProcessed = await _supplierProvider.GetSupplierPaymentsAsync(options, _sampleContext);

            return Ok(recordsProcessed);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] SupplierRequestOptions options)
        {
            var startTime = DateTime.Now;
            var resultsBuilder = new StringBuilder($"Beginning Supplier.Post() at { startTime:yyyy - MM - dd H: mm: ss}.\n");

            var result = await _supplierProvider.GetAllSuppliersAsync(options ?? _supplierRequestOptions, _sampleContext);

            resultsBuilder.AppendLine($"Total records processed: {result}.");

            var endTime = DateTime.Now;
            resultsBuilder.AppendLine($"Total execution time: {Math.Round(endTime.Subtract(startTime).TotalMinutes, 1)} minutes, ({Math.Round(endTime.Subtract(startTime).TotalSeconds, 2)} seconds).");

            return Ok(resultsBuilder.ToString());
        }
    }
}