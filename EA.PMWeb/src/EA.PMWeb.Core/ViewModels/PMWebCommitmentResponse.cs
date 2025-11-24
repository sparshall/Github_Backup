using EA.PMWeb.Core.Models.Commitments.svc;
using System.Collections.Generic;

namespace EA.PMWeb.ViewModels
{
    public class PMWebCommitmentResponse
    {
        public IList<CommitmentInfo> Commitments { get; set; }
    }
}
