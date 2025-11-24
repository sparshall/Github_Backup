using EA.Mulesoft.Models;
using EA.Mulesoft.Providers;
using System.Threading.Tasks;
using wdcchtoarch.Data;

namespace wdcchtoarch
{
    public interface IMulesoftManager
    {
        Task<int> GetAllCostCenterHierarchyAsync();
        string CorrelationId { get; set; }
    }
    public class MulesoftManager : IMulesoftManager
    {
        private readonly IntDBContext _dbContext;
       
        private readonly IOrganizationProvider _organizationProvider;

        private string correlationId;

        public string CorrelationId
        {
            get { return correlationId; }
            set
            {
                correlationId = value;
                _organizationProvider.SetCorrelationId(value);
            }

        }

        public MulesoftManager(IOrganizationProvider organizationProvider, IntDBContext dbContext)
        {
            _organizationProvider = organizationProvider;
            _dbContext = dbContext;
        }

        #region [ ==== Cost Center Hierarchy Logic =======]
        /// <summary>
        /// This method is to Get all the Cost Center related data from mulesoft end point 
        /// and store it onto the destination database i.e, [wdcchtoarchDestination_Dev].  
        /// </summary>
        public async Task<int> GetAllCostCenterHierarchyAsync()
        {
            var options = new CostCenterHierarchyRequestOptions();
            var responseValue = await _organizationProvider.GetCostCenterHierarchyAsync(options, _dbContext);
            return responseValue;
        }
        #endregion
    }
}
