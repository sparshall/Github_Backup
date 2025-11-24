
using System;
using EA.Maximo.Wrappers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace EA.Maximo.Models.MXmxwo
{
    public class MXwo
    {
        public Member[] member { get; set; }
        public Responseinfo responseInfo { get; set; }
        public string href { get; set; }
    }

    public class Responseinfo
    {
        public Nextpage nextPage { get; set; }
        public int totalCount { get; set; }
        public int pagenum { get; set; }
        public string href { get; set; }
        public int totalPages { get; set; }
    }

    public class Nextpage
    {
        public string href { get; set; }
    }

    public class Member
    {
        ILogger<Member> _logger; 
        public Member(ILogger<Member> logger)
        {
            _logger = logger;
        }
        public float actoutlabhrs { get; set; }
        public DateTime lastcopylinkdate { get; set; }
        public float estatapproutlabhrs { get; set; }
        public bool chargestore { get; set; }
        public string status_description { get; set; }
        public bool inctasksinsched { get; set; }
        public float estatapprintlabhrs { get; set; }
        public string wonum { get; set; }
        public string woclass { get; set; }
        public bool woisswap { get; set; }
        public DateTime reportdate { get; set; }
        public bool covid2 { get; set; }
        public bool covid1 { get; set; }
        public int workorderid { get; set; }
        public float estatapprservcost { get; set; }
        public string _rowstamp { get; set; }
        public float outmatcost { get; set; }
        public string orgid { get; set; }
        public float actintlabcost { get; set; }
        public string siteid { get; set; }
        public string href { get; set; }
        public string wo5 { get; set; }
        public bool apptrequired { get; set; }
        public float outlabcost { get; set; }
        public bool pluscloop { get; set; }
        public DateTime statusdate { get; set; }
        public string firstapprstatus { get; set; }
        public string woeq5 { get; set; }
        public string woeq6 { get; set; }
        public float estlabcost { get; set; }
        public float estdur { get; set; }
        public int wopriority { get; set; }
        public bool hasfollowupwork { get; set; }
        public float estoutlabcost { get; set; }
        public bool los { get; set; }
        public float acttoolcost { get; set; }
        public string worktype { get; set; }
        public bool statusiface { get; set; }
        public float actmatcost { get; set; }
        public bool pluscismobile { get; set; }
        public string assetlocpriority_description { get; set; }
        public bool ignorediavail { get; set; }
        public bool aos { get; set; }
        public float estoutlabhrs { get; set; }
        public bool haschildren { get; set; }
        public float esttoolcost { get; set; }
        public bool interruptible { get; set; }
        public string crewid { get; set; }
        public string changeby { get; set; }
        public string newchildclass { get; set; }
        public string wogroup { get; set; }
        public float estatapproutlabcost { get; set; }
        public string wopriority_description { get; set; }
        public bool lms { get; set; }
        public bool wol4 { get; set; }
        public bool parentchgsstatus { get; set; }
        public string assetnum { get; set; }
        public DateTime changedate { get; set; }
        public string phone { get; set; }
        public bool istask { get; set; }
        public string location { get; set; }
        public float estatapprmatcost { get; set; }
        public float actservcost { get; set; }
        public bool historyflag { get; set; }
        public string lead { get; set; }
        public DateTime actstart { get; set; }
        public float actlabcost { get; set; }
        public float actlabcost2 { get; set; }
        public float actoutlabcost { get; set; }
        public bool flowactionassist { get; set; }
        public string reportedby { get; set; }
        public string description { get; set; }
        public float estatapprlabcost { get; set; }
        public string wojo4_description { get; set; }
        public float estmatcost { get; set; }
        public bool flowcontrolled { get; set; }
        public string woclass_description { get; set; }
        public bool suspendflow { get; set; }
        public string status { get; set; }
        public bool nestedjpinprocess { get; set; }
        public float estservcost { get; set; }
        public bool ignoresrmavail { get; set; }
        public bool repairlocflag { get; set; }
        public DateTime respondby { get; set; }
        public float estintlabhrs { get; set; }
        public bool ams { get; set; }
        public bool woacceptscharges { get; set; }
        public float actintlabhrs { get; set; }
        public string persongroup { get; set; }
        public float estintlabcost { get; set; }
        public float actlabhrs { get; set; }
        public string failurecode { get; set; }
        public float outtoolcost { get; set; }
        public float estlabhrs { get; set; }
        public float estatapprlabhrs { get; set; }
        public float estatapprtoolcost { get; set; }
        public int assetlocpriority { get; set; }
        public string onbehalfof { get; set; }
        public int calcpriority { get; set; }
        public DateTime actfinish { get; set; }
        private string _glaccount;
        public string glaccount
        {
            get { return _glaccount; }
            set
            {
                try
                {
                    _glaccount = value;
                    if (_glaccount != null)
                    {
                        //new logic
                        if (_glaccount.Split(" ").Length == 2)
                        {
                            var split = _glaccount.Split(" ");

                            var first = split[0];
                            this.MaximoIsp = first.Split("-")[0];
                            this.CompanyCode = first.Split("-")[1];
                            var second = split[1];
                            this.CostCenter = second.Split("-")[0];
                            this.SpendCategory = second.Split("-")[1];
                            if  (second.Split("-").Length == 3)
                            { this.RevenueCategory = second.Split("-")[2]; }
                        }
                        //legacy
                        else
                        {
                            var split = _glaccount.Split("-");
                            if (split.Length == 3)
                            {
                                this.MaximoIsp = split[0];
                                this.CostCenter = split[1];
                                this.SpendCategory = split[2];
                            }
                            else
                            {
                                this.MaximoIsp = split[0];
                                this.CostCenter = split[1];
                                this.SpendCategory = split[2];
                                this.RevenueCategory = split[3];
                            }
                            this.CompanyCode = "CP00001";
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Invalid GLAccount value:" + ex.Message);
                    this.Errors = "Invalid GLAccount value:" + ex.Message;
                }
            }
        }
        [JsonIgnore]
        public string Errors { get; set; }

        [JsonIgnore]
        public string MaximoIsp { get; set; } = "";
        [JsonIgnore]
        public string CostCenter { get; set; } = "";
        [JsonIgnore]
        public string RevenueCategory { get; set; } = "";
        [JsonIgnore]
        public string SpendCategory { get; set; } = "";
        [JsonIgnore]
        public string CompanyCode { get; set; } = "";

        public string wojo4 { get; set; }
        public DateTime targstartdate { get; set; }
        public bool downtime { get; set; }
        public bool reqasstdwntime { get; set; }
        public string crewid_description { get; set; }
        public float estatapprintlabcost { get; set; }
        public bool disabled { get; set; }
        public DateTime faildate { get; set; }
        public string problemcode { get; set; }
        public string description_longdescription { get; set; }
        public string pluscfrequnit { get; set; }
        public string jpnum { get; set; }
        public string supervisor { get; set; }
        public string pmnum { get; set; }
        public int pluscfrequency { get; set; }
        public DateTime targcompdate { get; set; }
        public string assignedownergroup { get; set; }
        public DateTime pmnextduedate { get; set; }
        public DateTime pmduedate { get; set; }
        public int pluscjprevnum { get; set; }
        public string ownergroup { get; set; }
        public object pluscfrequnit_description { get; set; }
        public int jobtaskid { get; set; }
        public string parent { get; set; }
        public int taskid { get; set; }
        public string woeq4 { get; set; }
        public string woeq7 { get; set; }
        public string woeq8 { get; set; }
        public int routestopid { get; set; }
        public string route { get; set; }
        public string woeq1 { get; set; }
        public DateTime schedstart { get; set; }
        public DateTime schedfinish { get; set; }
        public string wo4 { get; set; }
        public string vendor { get; set; }

    }

}


