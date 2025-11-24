using EA.Atrium.Model;
using System;
using System.Collections.Generic;

namespace EA.Atrium.Services.Person
{

    /// <summary>
    /// success response
    /// </summary>
    internal class CreateOrUpdatePersonSuccessResponse : BaseResponse
    {
    }

    /// <summary>
    /// partial response
    /// </summary>
    internal class CreateOrUpdatePersonPartialResponse : BaseResponse
    {
        internal class Data
        {
            public List<string> validation { get; set; }
            public List<string> processing { get; set; }
        }
        public Data data { get; set; }
    }

    /// <summary>
    /// error response
    /// </summary>
    internal class CreateOrUpdatePersonErrorResponse : BaseResponse
    {
    }
}


