
namespace EA.Maximo.Models.MXglcomp
{
    public class MXglcomp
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
        public string comptext { get; set; }
        public int glorder { get; set; }
        public string orgid { get; set; }
        public string compvalue { get; set; }
        public string userid { get; set; }
        public bool active { get; set; }
        public int glcomponentsid { get; set; }
    }
}


