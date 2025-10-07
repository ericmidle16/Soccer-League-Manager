/// <summary>
/// Creator: Eric Idle
/// Created: 2025/04/16
/// 
/// The interface for Player Accessor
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
    public interface IPlayerAccessor
    {
        List<PlayerVM> SelectAllPlayersByTeamID(int teamId);
        PlayerVM SelectPlayerByTeamIDPlayerID(int teamId, int playerId);
        int UpdatePlayerByTeamIDPlayerID(Player oldPlayer, Player newPlayer);
        bool InsertPlayerByTeamID(Player player);
        bool DeactivatePlayerByTeamIDPlayerID(int teamId, int playerId);
    }
}
