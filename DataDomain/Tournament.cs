using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    public class Tournament
    {
        public int TournamentID { get; set; }
        public string Name {  get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
    }
}
