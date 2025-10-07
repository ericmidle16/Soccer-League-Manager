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
    public class MatchManager : IMatchManager
    {
        private IMatchAccessor _matchAccessor;

        public MatchManager()
        {
            _matchAccessor = new MatchAccessor();
        }
        public MatchManager(IMatchAccessor matchAccessor)
        {
            _matchAccessor = matchAccessor;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/30
        /// 
        /// This is to add a new Match
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="match"/>
        /// </remarks>
        public bool AddMatch(MatchVM match)
        {
            try
            {
                _matchAccessor.InsertMatch(match);
            }
            catch (Exception ex)
            {
                throw new Exception("Match data not available.", ex);
            }
            return true;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/30
        /// 
        /// This is to remove a match
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="matchId"/>
        /// </remarks>
        public bool DeleteMatchByMatchID(int matchId)
        {
            try
            {
                return _matchAccessor.DeactivateMatchByMatchID(matchId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/30
        /// 
        /// This is to grab all Matches
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// </remarks>
        public List<MatchVM> GetAllMatches()
        {
            List<MatchVM> matches = null;

            try
            {
                matches = _matchAccessor.SelectAllMatches();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Match data not available.", ex);
            }
            return matches;
        }

        public List<MatchVM> GetAllMatchesByTeamID(int teamId)
        {
            List<MatchVM> matches = null;

            try
            {
                matches = _matchAccessor.SelectAllMatchesByTeamID(teamId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Data no available", ex);
            }
            return matches;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/30
        /// 
        /// This is to grab a Match by its id
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="matchId"/> 
        /// </remarks>
        public MatchVM GetMatchByMatchID(int matchId)
        {
            MatchVM match = null;

            try
            {
                match = _matchAccessor.SelectMatchByMatchID(matchId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Match data not available.", ex);
            }
            return match;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/30
        /// 
        /// This is to update Match details
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="oldMatch"/>
        /// <paramref name="newMatch"/>
        /// </remarks>
        public bool UpdateMatch(MatchVM oldMatch, MatchVM newMatch)
        {
            bool result = false;
            try
            {
                result = (1 == _matchAccessor.UpdateMatchByMatchID(oldMatch, newMatch));
                if (!result)
                {
                    throw new ApplicationException("Duplicate Match records found.");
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
