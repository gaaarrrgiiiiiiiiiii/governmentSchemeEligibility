using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace govermentProj.Models
{
    public class Scheme
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Ministry { get; set; }
        public string Description { get; set; }
        public string Benefits { get; set; }
        public decimal Income_Limit { get; set; }
        public int Age_Min { get; set; }
        public int Age_Max { get; set; }
        public string Gender { get; set; }
        public string Caste { get; set; }
        public string Deadline { get; set; }
        public string State { get; set; }
        public bool Active { get; set; }

        // New properties
        public string SchemeType { get; set; }
        public string SponsoringBody { get; set; }
        public string ApplicationStart { get; set; }
        public string ApplicationDeadline { get; set; }
        public string Duration { get; set; }
        public string HowToApply { get; set; }
        public string DocumentsRequired { get; set; }
        public string OfficialWebsite { get; set; }
        public string Helpline { get; set; }
        public string DisbursementMode { get; set; }
        public bool RenewalRequired { get; set; }
        public int MaxApplicants { get; set; }
    }
}
