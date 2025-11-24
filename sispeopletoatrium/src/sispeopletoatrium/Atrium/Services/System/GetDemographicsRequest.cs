using System;

namespace EA.Atrium.Services.System
{

    /// <summary>
    /// request to get demographics
    /// </summary>
    internal class GetDemographicsRequest : BaseRequest
    {
        public bool include_deleted = false;

    }
}


