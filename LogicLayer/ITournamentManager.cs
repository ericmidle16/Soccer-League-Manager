using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface ITournamentManager
    {
        List<Tournament> GetAllTournaments();
        Tournament GetTournamentByTournamentID(int tournamentId);
        bool UpdateTournament(Tournament oldTournament, Tournament newTournament);
        bool AddTournament(Tournament tournament);
        bool DeleteTournamentByTournamentID(int tournamentId);
    }
}
