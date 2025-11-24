using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sisstutot2flexdan.Models.T2
{
    public class T2FlexSubclassification
    {
        public string Campus { get; set; }
        public string StudentType { get; set; }
        public string Status { get; set; }
        public string SubClassification { get; set; }

        public override bool Equals(Object obj)
        {
            //Make sure object is not null and types match
            if ((obj == null) || !this.GetType().Equals(obj.GetType()))
            {
                return false;
            }

            var comp = (T2FlexSubclassification)obj;
            if (this.Campus == comp.Campus
                && this.StudentType == comp.StudentType
                && this.Status == comp.Status
                )
                return true;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(this.Campus.GetHashCode()
                , this.StudentType.GetHashCode(),
                this.Status.GetHashCode());
        }
    }
}
