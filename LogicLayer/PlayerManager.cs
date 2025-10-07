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
    public class PlayerManager : IPlayerManager
    {
        private IPlayerAccessor _playerAccessor;

        public PlayerManager()
        {
            _playerAccessor = new PlayerAccessor();
        }
        public PlayerManager(IPlayerAccessor playerAccessor)
        {
            _playerAccessor = playerAccessor;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to add a new Player to a team
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="player"/>
        /// </remarks>
        public bool AddPlayerByTeamID(Player player)
        {
            try
            {
                _playerAccessor.InsertPlayerByTeamID(player);
            }
            catch (Exception ex)
            {
                throw new Exception("Player not added", ex);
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
        /// <paramref name="playerId"/>
        /// </remarks>
        public bool DeletePlayerByTeamIDPlayerID(int teamId, int playerId)
        {
            try
            {
                return _playerAccessor.DeactivatePlayerByTeamIDPlayerID(teamId, playerId);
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
        /// This is to grab all Players for a Team
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="teamId"/>
        /// </remarks>
        public List<PlayerVM> GetAllPlayersByTeamID(int teamId)
        {
            List<PlayerVM> players = null;

            try
            {
                players = _playerAccessor.SelectAllPlayersByTeamID(teamId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Data no available", ex);
            }
            return players;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to grab a specific player from a specific team
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="teamId"/>
        /// <paramref name="playerId"/>
        /// </remarks>
        public PlayerVM GetPlayerByTeamIDPlayerID(int teamId, int playerId)
        {
            PlayerVM player = null;

            try
            {
                player = _playerAccessor.SelectPlayerByTeamIDPlayerID(teamId, playerId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Data no available", ex);
            }
            return player;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to update Player details
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="oldPlayer"/>
        /// <paramref name="newPlayer"/>
        /// </remarks>
        public bool UpdatePlayerByTeamIDPlayerID(Player oldPlayer, Player newPlayer)
        {
            bool result = false;
            try
            {
                result = (1 == _playerAccessor.UpdatePlayerByTeamIDPlayerID(oldPlayer, newPlayer));
                if (!result)
                {
                    throw new ApplicationException("Duplicate player records found.");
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
