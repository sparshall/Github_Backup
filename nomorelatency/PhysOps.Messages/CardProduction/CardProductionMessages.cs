namespace PhysOps.Messages.CardProduction
{
    /// <summary>
    /// credentials were issued
    /// </summary>
    public class CardProductionCredentialsIssuedMessage
    {
        /// <summary>
        /// unique identity of BadgeMaster
        /// </summary>
        public string CardId { get; set; } = string.Empty;

    }
}