/// <summary>
/// Creator: Eric Idle
/// Created: 2025/04/16
/// 
/// The interface for Tournament Accessors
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
    public interface ITournamentAccessor
    {
        List<Tournament> SelectAllTournaments();
        Tournament SelectTournamentByTournamentID(int tournamentId);
        int UpdateTournamentByTournamentID(Tournament oldTournament, Tournament newTournament);
        bool InsertTournament(Tournament tournament);
        bool DeactivateTournamentByTournamentID(int tournamentId);
    }
}
