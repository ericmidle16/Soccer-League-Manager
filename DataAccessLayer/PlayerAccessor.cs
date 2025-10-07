using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class PlayerAccessor : IPlayerAccessor
    {
        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Deleting a Player record
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="teamId">The team ID for the object I want to delete </param>
        /// <param name="playerId">The player ID for the object I want to delete </param>
        /// <returns> Rows added </returns> 
        public bool DeactivatePlayerByTeamIDPlayerID(int teamId, int playerId)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_delete_player_by_playerid_teamid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@PlayerID", SqlDbType.Int)).Value = playerId;
            cmd.Parameters.Add(new SqlParameter("@TeamID", SqlDbType.Int)).Value = teamId;

            int rows;

            try
            {
                conn.Open();
                rows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return rows > 0;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Inserting a new Player record
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="player">The new player object </param>
        /// <returns> Rows added </returns> 
        public bool InsertPlayerByTeamID(Player player)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_player_by_teamid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@TeamID", SqlDbType.Int);
            cmd.Parameters.Add("@PositionID", SqlDbType.NVarChar, 255);
            cmd.Parameters.Add("@PositionTypeID", SqlDbType.NVarChar, 255);
            cmd.Parameters.Add("@GivenName", SqlDbType.NVarChar, 255);
            cmd.Parameters.Add("@FamilyName", SqlDbType.NVarChar, 255);
            cmd.Parameters.Add("@Age", SqlDbType.Int);
            cmd.Parameters.Add("@JerseyNumber", SqlDbType.NVarChar, 3);
            cmd.Parameters["@TeamID"].Value = player.TeamID;
            cmd.Parameters["@PositionID"].Value = player.PositionID;
            cmd.Parameters["@PositionTypeID"].Value = player.PositionTypeID;
            cmd.Parameters["@GivenName"].Value = player.GivenName;
            cmd.Parameters["@FamilyName"].Value = player.FamilyName;
            cmd.Parameters["@Age"].Value = player.Age;
            cmd.Parameters["@JerseyNumber"].Value = player.JerseyNumber;

            try
            {
                conn.Open();
                var r = cmd.ExecuteNonQuery();
                return r > 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Selects all players within a specific team in the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="teamId">The team id </param>
        /// <returns> A list of players </returns> 
        public List<PlayerVM> SelectAllPlayersByTeamID(int teamId)
        {
            List<PlayerVM> players = new List<PlayerVM>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_players_by_teamid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@TeamID", SqlDbType.Int);
            cmd.Parameters[0].Value = teamId;

            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    PlayerVM e = new PlayerVM();
                    e.PlayerID = r.GetInt32(0);
                    e.TeamID = r.GetInt32(1);
                    e.TeamName = r.GetString(2);
                    e.PositionID = r.GetString(3);
                    e.PositionTypeID = r.GetString(4);
                    e.GivenName = r.GetString(5);
                    e.FamilyName = r.GetString(6);
                    e.Age = r.GetInt32(7);
                    e.JerseyNumber = r.GetString(8);
                    e.Active = r.GetBoolean(9);

                    players.Add(e);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return players;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Selects a team by a TeamID within the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="teamId">The team id </param>
        /// <param name="playerId">The player id </param>
        /// <returns> A team object </returns> 
        public PlayerVM SelectPlayerByTeamIDPlayerID(int teamId, int playerId)
        {
            PlayerVM player = new PlayerVM();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_player_by_playerid_teamid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@PlayerID", SqlDbType.Int).Value = playerId;
            cmd.Parameters.Add("@TeamID", SqlDbType.Int).Value = teamId;

            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();

                if (r.HasRows)
                {
                    while (r.Read())
                    {
                        player.PlayerID = r.GetInt32(0);
                        player.TeamID = r.GetInt32(1);
                        player.PositionID = r.GetString(2);
                        player.PositionTypeID = r.GetString(3);
                        player.GivenName = r.GetString(4);
                        player.FamilyName = r.GetString(5);
                        player.Age = r.GetInt32(6);
                        player.JerseyNumber = r.GetString(7);
                        player.Active = r.GetBoolean(8);
                    }
                }
                else
                {
                    throw new Exception("No data found.");
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return player;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Updates the current team selected
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="oldPlayer">The old player details </param>
        /// <param name="newPlayer">The new player details</param>
        /// <returns> Rows updated </returns> 
        public int UpdatePlayerByTeamIDPlayerID(Player oldPlayer, Player newPlayer)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_player_by_playerid_teamid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@PlayerID", oldPlayer.PlayerID);
            cmd.Parameters.AddWithValue("@TeamID", oldPlayer.TeamID);
            cmd.Parameters.AddWithValue("@OldPositionID", oldPlayer.PositionID);
            cmd.Parameters.AddWithValue("@OldPositionTypeID", oldPlayer.PositionTypeID);
            cmd.Parameters.AddWithValue("@OldGivenName", oldPlayer.GivenName);
            cmd.Parameters.AddWithValue("@OldFamilyName", oldPlayer.FamilyName);
            cmd.Parameters.AddWithValue("@OldAge", oldPlayer.Age);
            cmd.Parameters.AddWithValue("@OldJerseyNumber", oldPlayer.JerseyNumber);
            cmd.Parameters.AddWithValue("@OldActive", oldPlayer.Active);
            cmd.Parameters.AddWithValue("@NewPositionID", newPlayer.PositionID);
            cmd.Parameters.AddWithValue("@NewPositionTypeID", newPlayer.PositionTypeID);
            cmd.Parameters.AddWithValue("@NewGivenName", newPlayer.GivenName);
            cmd.Parameters.AddWithValue("@NewFamilyName", newPlayer.FamilyName);
            cmd.Parameters.AddWithValue("@NewAge", newPlayer.Age);
            cmd.Parameters.AddWithValue("@NewJerseyNumber", newPlayer.JerseyNumber);
            cmd.Parameters.AddWithValue("@NewActive", newPlayer.Active);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new ArgumentException("Player data not found. Did you update somewhere else?");
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
    }
}
