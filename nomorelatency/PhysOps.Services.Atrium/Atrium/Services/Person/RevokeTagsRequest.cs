using System;
using System.Collections.Generic;

namespace EA.Atrium.Services.Person
{

    /// <summary>
    /// revoke a tag
    /// </summary>
    internal class RevokeTagsRequest : BaseRequest
    {
        public string campus_id { get; set; } = string.Empty;
        public List<int> ids = new();
    }
}


