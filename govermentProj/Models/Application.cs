using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace govermentProj.Models
{
    public class Application
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public int SchemeId { get; set; }
        public string SchemeName { get; set; }
        public string Status { get; set; }
        public DateTime AppliedAt { get; set; }
        public string Remarks { get; set; }
    }
}
