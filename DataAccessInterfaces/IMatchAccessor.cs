/// <summary>
/// Creator: Eric Idle
/// Created: 2025/04/16
/// 
/// The interface for Match Accessor
/// 
/// </summary>
///
/// <remarks>
/// Updater Name
/// Updated: yyyy/mm/dd
/// </remarks>
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
    public interface IMatchAccessor
    {
        List<MatchVM> SelectAllMatches();
        List<MatchVM> SelectAllMatchesByTeamID(int teamId);
        MatchVM SelectMatchByMatchID(int matchId);
        int UpdateMatchByMatchID(MatchVM oldMatch, MatchVM newMatch);
        bool InsertMatch(MatchVM match);
        bool DeactivateMatchByMatchID(int matchId);
    }
}
