/// <summary>
/// Creator: Eric Idle
/// Created: 2025/04/16
/// 
/// The interface for Team Accessors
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
    public interface ITeamAccessor
    {
        List<Team> SelectAllTeams();
        Team SelectTeamByTeamID(int teamId);
        int UpdateTeamByTeamID(Team oldTeam, Team newTeam);
        bool InsertTeam(Team team);
        bool DeactivateTeamByTeamID(int teamId);
    }
}
