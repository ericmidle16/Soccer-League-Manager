using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface ITeamManager
    {
        List<Team> GetAllTeams();
        Team GetTeamByTeamID(int teamId);
        bool UpdateTeam(Team oldTeam, Team newTeam);
        bool AddTeam(Team team);
        bool DeleteTeamByTeamID(int teamId);
    }
}
