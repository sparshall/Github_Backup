using System;
using System.Collections.Generic;

namespace EA.Atrium.Model.Person
{
    /// <summary>
    /// AtriumPerson
    /// </summary>
    public class AtriumPerson
    {
        public AtriumPerson(int wuPeopleId)
        {
            WuPeopleId = wuPeopleId;
        }
        public AtriumPerson(string wuPeopleId)
        {
            WuPeopleId = Convert.ToInt32( wuPeopleId );
        }

        public int WuPeopleId { get; set; }
        public AtriumPersonInformation Information { get; set; } = new AtriumPersonInformation();
        public List<AtriumPersonLabel> Labels { get; set; } = new List<AtriumPersonLabel>();
        public List<AtriumPersonDemographic> Demographics { get; set; } = new List<AtriumPersonDemographic>();
        public List<AtriumPersonAddress> Addresses { get; set; } = new List<AtriumPersonAddress>();
        public List<AtriumPersonAccount> Accounts{ get; set; } = new List<AtriumPersonAccount>();
        public List<AtriumPersonCard> Cards { get; set; } = new List<AtriumPersonCard>();
        public List<AtriumPersonEmail> Emails { get; set; } = new List<AtriumPersonEmail>();
        public List<AtriumPersonPhone> Phones { get; set; } = new List<AtriumPersonPhone>();
        public List<AtriumPersonTag> Tags { get; set; } = new List<AtriumPersonTag>();

    }
}
