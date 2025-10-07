using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class TeamAccessor : ITeamAccessor
    {
        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Deleting a Team record
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="teamId">The team ID for the object I want to delete </param>
        /// <returns> Rows added </returns> 
        public bool DeactivateTeamByTeamID(int teamId)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_delete_team_by_teamid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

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
        /// Inserting a new Team record
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="team">The new team object </param>
        /// <returns> Rows added </returns> 
        public bool InsertTeam(Team team)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_team", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@UserID", SqlDbType.Int)).Value = team.UserID;
            cmd.Parameters.Add(new SqlParameter("@Name", SqlDbType.VarChar, 255)).Value = team.Name;
            cmd.Parameters.Add(new SqlParameter("@City", SqlDbType.VarChar, 255)).Value = team.City;
            cmd.Parameters.Add(new SqlParameter("@State", SqlDbType.VarChar, 255)).Value = team.State;
            cmd.Parameters.Add(new SqlParameter("@Country", SqlDbType.VarChar, 255)).Value = team.Country;
            //cmd.Parameters.Add(new SqlParameter("@Active", SqlDbType.Bit)).Value = team.Active;

            try
            {
                conn.Open();
                var r = cmd.ExecuteNonQuery();
                return true;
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
        /// Selects all teams within the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <returns> A list of teams </returns> 
        public List<Team> SelectAllTeams()
        {
            List<Team> teams = new List<Team>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_teams", conn);
            cmd.CommandType = CommandType.StoredProcedure;


            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    Team t = new Team();
                    t.TeamID = r.GetInt32(0);
                    t.UserID = r.GetInt32(1);
                    t.Name = r.GetString(2);
                    t.City = r.GetString(3);
                    t.State = r.GetString(4);
                    t.Country = r.GetString(5);
                    t.Active = r.GetBoolean(6);

                    teams.Add(t);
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

            return teams;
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
        /// <returns> A team object </returns> 
        public Team SelectTeamByTeamID(int teamId)
        {
            Team team = new Team();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_team_by_teamid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@TeamID", SqlDbType.Int).Value = teamId;

            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();

                if (r.HasRows)
                {
                    while (r.Read())
                    {
                        team.TeamID = r.GetInt32(0);
                        team.UserID = r.GetInt32(1);
                        team.Name = r.GetString(2);
                        team.City = r.GetString(3);
                        team.State = r.GetString(4);
                        team.Country = r.GetString(5);
                        team.Active = r.GetBoolean(6);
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

            return team;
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
        /// <param name="oldTeam">The old team details </param>
        /// <param name="newTeam">The new team details</param>
        /// <returns> Rows updated </returns> 
        public int UpdateTeamByTeamID(Team oldTeam, Team newTeam)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_team_by_teamid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TeamID", oldTeam.TeamID);
            cmd.Parameters.AddWithValue("@UserID", oldTeam.UserID);
            cmd.Parameters.AddWithValue("@OldName", oldTeam.Name);
            cmd.Parameters.AddWithValue("@OldCity", oldTeam.City);
            cmd.Parameters.AddWithValue("@OldState", oldTeam.State);
            cmd.Parameters.AddWithValue("@OldCountry", oldTeam.Country);
            cmd.Parameters.AddWithValue("@OldActive", oldTeam.Active);
            cmd.Parameters.AddWithValue("@NewName", newTeam.Name);
            cmd.Parameters.AddWithValue("@NewCity", newTeam.City);
            cmd.Parameters.AddWithValue("@NewState", newTeam.State);
            cmd.Parameters.AddWithValue("@NewCountry", newTeam.Country);
            cmd.Parameters.AddWithValue("@NewActive", newTeam.Active);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new ArgumentException("Team data not found. Did you update somewhere else?");
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
    }
}
