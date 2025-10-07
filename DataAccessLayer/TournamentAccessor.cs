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
    public class TournamentAccessor : ITournamentAccessor
    {
        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Deleting a Tournament record
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="tournamentId">The id of the tournament object </param>
        /// <returns> Rows deleted </returns> 
        public bool DeactivateTournamentByTournamentID(int tournamentId)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_delete_tournament_by_tournamentid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@TournamentID", SqlDbType.Int)).Value = tournamentId;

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
        /// Inserting a new Tournament record
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="tournament">The new tournament object </param>
        /// <returns> Rows added </returns> 
        public bool InsertTournament(Tournament tournament)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_tournament", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@Name", SqlDbType.VarChar, 255)).Value = tournament.Name;
            cmd.Parameters.Add(new SqlParameter("@Description", SqlDbType.VarChar, 255)).Value = tournament.Description;
            cmd.Parameters.Add(new SqlParameter("@Active", SqlDbType.Bit)).Value = tournament.Active;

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
        /// Selects all tournaments within the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <returns> A list of tournaments </returns> 
        public List<Tournament> SelectAllTournaments()
        {
            List<Tournament> tournaments = new List<Tournament>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_tournaments", conn);
            cmd.CommandType = CommandType.StoredProcedure;


            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    Tournament t = new Tournament();
                    t.TournamentID = r.GetInt32(0);
                    t.Name = r.GetString(1);
                    t.Description = r.GetString(2);
                    t.Active = r.GetBoolean(3);

                    tournaments.Add(t);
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

            return tournaments;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Selects a tournament by a TournamentId within the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="tournamentId">The id of the tournament object </param>
        /// <returns> A tournament object </returns> 
        public Tournament SelectTournamentByTournamentID(int tournamentId)
        {
            Tournament tournament = new Tournament();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_tournament_by_tournamentid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@TournamentID", SqlDbType.Int).Value = tournamentId;

            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();

                if (r.HasRows)
                {
                    while (r.Read())
                    {
                        tournament.TournamentID = r.GetInt32(0);
                        tournament.Name = r.GetString(1);
                        tournament.Description = r.GetString(2);
                        tournament.Active = r.GetBoolean(3);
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

            return tournament;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Updates the current tournament selected
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="oldTournament">The old tournament details </param>
        /// <param name="newTournament">The new tournament details</param>
        /// <returns> Rows updated </returns> 
        public int UpdateTournamentByTournamentID(Tournament oldTournament, Tournament newTournament)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_tournament_by_tournamentid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@TournamentID", oldTournament.TournamentID);
            cmd.Parameters.AddWithValue("@OldName", oldTournament.Name);
            cmd.Parameters.AddWithValue("@OldDescription", oldTournament.Description);
            cmd.Parameters.AddWithValue("@OldActive", oldTournament.Active);
            cmd.Parameters.AddWithValue("@NewName", newTournament.Name);
            cmd.Parameters.AddWithValue("@NewDescription", newTournament.Description);
            cmd.Parameters.AddWithValue("@NewActive", newTournament.Active);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new ArgumentException("Tournament data not found. Did you update somewhere else?");
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
    }
}
