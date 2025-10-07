using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    public class Contract
    {
        public int ContractID { get; set; }
        public int PlayerID { get; set; }
        public int TeamID { get; set; }
        public double Salary { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool Active { get; set; }

    }

    public class ContractVM : Contract
    {
        public string FamilyName { get; set; }
        public string GivenName { get; set; }
        public string TeamName { get; set; }
    }
}


