using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface IMatchManager
    {
        List<MatchVM> GetAllMatches();
        List<MatchVM> GetAllMatchesByTeamID(int teamId);
        MatchVM GetMatchByMatchID(int matchId);
        bool UpdateMatch(MatchVM oldMatch, MatchVM newMatch);
        bool AddMatch(MatchVM match);
        bool DeleteMatchByMatchID(int matchId);
    }
}
