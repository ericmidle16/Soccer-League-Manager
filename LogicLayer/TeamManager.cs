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
    public class TeamManager : ITeamManager
    {
        private ITeamAccessor _teamAccessor;

        public TeamManager()
        {
            _teamAccessor = new TeamAccessor();
        }
        public TeamManager(ITeamAccessor teamAccessor)
        {
            _teamAccessor = teamAccessor;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to add a new Team
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="team"/>
        /// </remarks>
        public bool AddTeam(Team team)
        {
            try
            {
                _teamAccessor.InsertTeam(team);
            }
            catch (Exception ex)
            {
                throw new Exception("Data not available", ex);
            }
            return true;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to remove a team
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="teamId"/>
        /// </remarks>
        public bool DeleteTeamByTeamID(int teamId)
        {
            try
            {
                return _teamAccessor.DeactivateTeamByTeamID(teamId);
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
        /// This is to grab all Teams
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// </remarks>
        public List<Team> GetAllTeams()
        {
            List<Team> teams = null;

            try
            {
                teams = _teamAccessor.SelectAllTeams();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Data no available", ex);
            }
            return teams;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to grab a specific Team
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="teamId"/>
        /// </remarks>
        public Team GetTeamByTeamID(int teamId)
        {
            Team team = null;

            try
            {
                team = _teamAccessor.SelectTeamByTeamID(teamId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Data no available", ex);
            }
            return team;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to update Team details
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="oldTeam"/>
        /// <paramref name="newTeam"/>
        /// </remarks>
        public bool UpdateTeam(Team oldTeam, Team newTeam)
        {
            bool result = false;
            try
            {
                result = (1 == _teamAccessor.UpdateTeamByTeamID(oldTeam, newTeam));
                if (!result)
                {
                    throw new ApplicationException("Duplicate Team records found.");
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
