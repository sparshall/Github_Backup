namespace cardprodprovtobmtable.Services
{
    public interface IProcessData
    {
        /// <summary>
        /// Method that loads results to target system
        /// </summary>
        /// <param name="CorrelationID"></param>
        /// <returns>Number of records written</returns>
        Task LoadAsync(string draId, string CorrelationID);

        /// <summary>
                /// Transform Method.
                /// </summary>
                /// <param name="CorrelationID"></param>
                /// <returns> Number of records transformed.</returns>
        // int TransformData(string CorrelationID);

        /// <summary>
                /// Method that writes records to Filesystem.
                /// </summary>
                /// <param name="CorrelationID"></param>
                /// <returns>Number of records written</returns>
        // int WriteData(string CorrelationID);   


        
    }
}