using System.Collections.Generic;

namespace EA.Atrium.Model.System
{
    /// <summary>
    /// atrium demographic and its options
    /// </summary>
    public class AtriumSystemDemographic
    {
        public int DemographicId { get; set; }
        public string DemographicName { get; set; }
        public bool WasDeleted { get; set; }
        public List<DemographicOption> Options { get; set; }

        public class DemographicOption
        {
            public int DemographicOptionId { get; set; }
            public string DemographicOptionName { get; set; }
            public bool WasDeleted { get; set; }
        }
    }
}
