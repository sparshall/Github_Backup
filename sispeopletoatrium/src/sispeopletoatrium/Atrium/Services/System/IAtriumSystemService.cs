using EA.Atrium.Model.System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EA.Atrium.Services.System
{
    public interface IAtriumSystemService
    {
        /// <summary>
        /// return configured demographics
        /// </summary>
        Task<AtriumResult<List<AtriumSystemDemographic>>> GetDemographicsAsync(bool includeDeleted = false);

    }
}
