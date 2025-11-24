using wdstutowusmfusion.Models;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wdstutowusmfusion.UnitTests.Services
{
    public class ProcessData_SendWarningEmailTests
    {
        ProcessDataDependencies d = new ProcessDataDependencies();

        [Fact]
        public void SendWarningEmail_CallsEmailServiceWithWarnings()
        {
            var correlationId = "Some Correlation Id";
            var expectedWarnings = new List<WarningMessage>() { new WarningMessage() { Message = "Warning Message" } };
            d.ProcessData.Warnings = expectedWarnings;


            d.ProcessData.SendWarningEmail(correlationId);


            d.EmailService.Verify(x => x.SendCustomListAsync(expectedWarnings, null, null, null, null, null, null, null, default), Times.Once());
        }

        [Fact]
        public void SendWarningEmail_DoesNotSendWarningEmailIfNoWarningsArePresent()
        {
            var correlationId = "Some Correlation Id";
            d.ProcessData.Warnings = new List<WarningMessage>();


            d.ProcessData.SendWarningEmail(correlationId);


            d.EmailService.Verify(x => x.SendCustomListAsync(It.IsAny<List<WarningMessage>>(), null, null, null, null, null, null, null, default), Times.Never());
        }
    }
}
