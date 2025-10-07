using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class TournamentManager : ITournamentManager
    {
        private ITournamentAccessor _tournamentAccessor;

        public TournamentManager()
        {
            _tournamentAccessor = new TournamentAccessor();
        }
        public TournamentManager(ITournamentAccessor tournamentAccessor)
        {
            _tournamentAccessor = tournamentAccessor;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to add a new Tournament
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="tournament"/>
        /// </remarks>
        public bool AddTournament(Tournament tournament)
        {
            try
            {
                _tournamentAccessor.InsertTournament(tournament);
            }
            catch (Exception ex)
            {
                throw new Exception("Tournament not added.", ex);
            }
            return true;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to delete a Tournament
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// </remarks>
        public bool DeleteTournamentByTournamentID(int tournamentId)
        {
            try
            {
                return _tournamentAccessor.DeactivateTournamentByTournamentID(tournamentId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to grab all Tournaments
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// </remarks>
        public List<Tournament> GetAllTournaments()
        {
            List<Tournament> tournaments = null;

            try
            {
                tournaments = _tournamentAccessor.SelectAllTournaments();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Tournament list not available", ex);
            }
            return tournaments;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to grab a specific Tournament
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="tournamentId"/>
        /// </remarks>
        public Tournament GetTournamentByTournamentID(int tournamentId)
        {
            Tournament tournament = null;

            try
            {
                tournament = _tournamentAccessor.SelectTournamentByTournamentID(tournamentId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Tournament not available.", ex);
            }
            return tournament;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to update Tournament details
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="oldTournament"/>
        /// <paramref name="newTournament"/>
        /// </remarks>
        public bool UpdateTournament(Tournament oldTournament, Tournament newTournament)
        {
            bool result = false;
            try
            {
                result = (1 == _tournamentAccessor.UpdateTournamentByTournamentID(oldTournament, newTournament));
                if (!result)
                {
                    throw new ApplicationException("Duplicate Tournament records found.");
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException(ex.Message);
            }
            return result;
        }
    }
}
