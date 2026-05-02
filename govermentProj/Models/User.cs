using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace govermentProj.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public int Age { get; set; }
        public decimal Income { get; set; }
        public string Gender { get; set; }
        public string Caste { get; set; }
        public string State { get; set; }
    }
}
