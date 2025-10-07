using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{

    public class Player
    {
        public int PlayerID {  get; set; }
        public int TeamID { get; set; }
        public string PositionID { get; set; }
        public string PositionTypeID { get; set; }
        public string GivenName { get; set; }
        public string FamilyName { get; set; }
        public int Age { get; set; }
        public string JerseyNumber { get; set; }
        public bool Active { get; set; }
    }

    public class PlayerVM : Player
    {
        public string TeamName { get; set; }
    }

}
