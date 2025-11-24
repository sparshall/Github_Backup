using System;

namespace EA.Atrium.Model.Person
{
    public class AtriumPersonAccount
    {
        public int? AccountId { get; set; }
        public int AccountDefinitionId { get; set; }
        public string AccountType { get; set; }
        public string Name { get; set; }
        public int StatusId { get; set; }
        public string Status { get; set; }
        public string Currency { get; set; }
        public int? Balance { get; set; } = null;
        public int? OnlineCreditLimit { get; set; } = null;
        public int? OfflineCreditLimit { get; set; } = null;
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? LastUsed { get; set; }

    }
}
