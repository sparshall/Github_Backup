namespace EA.Atrium.Services
{
    /// <summary>
    /// base for all requests to atrium
    /// </summary>
    /// <remarks>
    /// username and password are required for all requests
    /// </remarks>
    public abstract class BaseRequest
    {
        public string username { get; set; }
        public string password { get; set; }
    }
}
