using EA.Mulesoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.Mulesoft.Validators
{
    public interface IAthleticTeamOptionsValidator : IBaseOptionsValidator
    {
        IList<string> ValidateAthleticTeamsOptions(AthleticTeamsRequestOptions options);
        IList<string> ValidateAthleticTeamMembershipOptions(AthleticTeamMembershipRequestOptions options);
    }
    public class AthleticTeamOptionsValidator : BaseOptionsValidator, IAthleticTeamOptionsValidator
    {
        public IList<string> ValidateAthleticTeamsOptions(AthleticTeamsRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);
            return errors;
        }

        public IList<string> ValidateAthleticTeamMembershipOptions(AthleticTeamMembershipRequestOptions options)
        {
            var errors = ValidateBaseOptions(options);
            return errors;
        }
    }
}
