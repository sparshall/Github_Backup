using System;
using System.Collections.Generic;

namespace EA.Maximo.Models.MXPerson
{
    public class MXPerson
    {
        public Member[] member { get; set; }
        public Responseinfo responseInfo { get; set; }
        public string href { get; set; }
    }

    public class Responseinfo
    {
        public string href { get; set; }
    }

    public class Member
    {
        public bool acceptingwfmail { get; set; }
        public string department { get; set; }
        public string employeetype { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string locationsite { get; set; }
        public bool loctoservreq { get; set; }
        public string personid { get; set; }
        public string primaryemail { get; set; }
        public string primaryphone { get; set; }
        public List<Email> email { get; set; }
        public List<Phone> phone { get; set; }
        public string status { get; set; }
        public DateTime statusdate { get; set; }
        public bool statusiface { get; set; }
        public string title { get; set; }
    }

    public class Email
    {
        public string emailaddress { get; set; }
        public bool isprimary { get; set; }
    }

    public class Phone
    {
        public bool isprimary { get; set; }
        public string phonenum { get; set; }
    }
}