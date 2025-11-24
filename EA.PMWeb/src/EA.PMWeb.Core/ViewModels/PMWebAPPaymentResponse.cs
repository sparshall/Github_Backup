using System.Collections.Generic;
using EA.PMWeb.Core.Models.ApPayments.svc;

namespace EA.PMWeb.Core.ViewModels
{
    public class PMWebAPPaymentResponse
    {
        public List<APPayment> APPayments { get; set; }
    }
}