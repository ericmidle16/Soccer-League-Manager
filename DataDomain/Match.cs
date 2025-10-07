using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    public class Match
    {
        public int MatchID { get; set; }
        public int LocationID { get; set; }
        public int TournamentID { get; set; }
        public int TeamOne { get; set; }
        public int TeamTwo { get; set; }
        public DateTime Date { get; set; }
        public int ScoreOne { get; set; }
        public int ScoreTwo { get; set; }
        
    }

    public class MatchVM : Match
    {
        public string LocationName { get; set; }
        public string TournamentName { get; set; }
        public string TeamOneName { get; set; }
        public string TeamTwoName { get; set; }

    }

}
