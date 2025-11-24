using System;

namespace EA.Atrium.Model.Person
{
    /// <summary>
    /// identity card
    /// </summary>
    public class AtriumPersonCard
    {
        public int CardId { get; set; }
        public int CardTypeId { get; set; }
        public string CardTypeType { get; set; }
        public string CardNumberOrValue { get; set; }
        public DateTime? ExpirationDate { get; set; } = null;
        public int CardStatusId { get; set; }
        public string CardStatus { get; set; }
    }
}
