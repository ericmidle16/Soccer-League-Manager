using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface IPlayerManager
    {
        List<PlayerVM> GetAllPlayersByTeamID(int teamId);
        PlayerVM GetPlayerByTeamIDPlayerID(int teamId, int playerId);
        bool UpdatePlayerByTeamIDPlayerID(Player oldPlayer, Player newPlayer);
        bool AddPlayerByTeamID(Player player);
        bool DeletePlayerByTeamIDPlayerID(int teamId, int playerId);
    }
}
