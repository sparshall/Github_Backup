namespace wdhrtobmhubpers.Services
{
    public interface IMulesoftManager
    {
        /// <summary>
        /// This method is to Get all the Worker related data from mulesoft end point with 
        /// Delta from and Delta to (i.e, only last 5 days of data from current run date) based on the last run date on the history table
        /// and store it onto the destination database  
        /// </summary>
        /// <param name="correlationId">correlation id for the request</param>
        /// <param name="deltaFrom">start of the delta</param>
        /// <param name="deltaTo">end of the delta (inclusive)</param>
        /// <returns>number of workers</returns>
        Task<int> GetAllWorkersAsync(string correlationId);
    }
}
