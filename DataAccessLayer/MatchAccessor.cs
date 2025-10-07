using DataAccessInterfaces;
using DataDomain;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DataAccessLayer
{
    public class MatchAccessor : IMatchAccessor
    {
        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/30
        /// 
        /// Deleting a Match record
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="matchId">The match ID for the object I want to delete </param>
        /// <returns> Rows added </returns> 
        public bool DeactivateMatchByMatchID(int matchId)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_delete_match_by_matchid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@MatchID", SqlDbType.Int)).Value = matchId;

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
        /// Created: 2025/04/30
        /// 
        /// Inserting a new Match record
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="match">The new match object </param>
        /// <returns> Rows added </returns> 
        public bool InsertMatch(MatchVM match)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_match", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@LocationName", SqlDbType.VarChar, 255)).Value = match.LocationName;
            cmd.Parameters.Add(new SqlParameter("@TournamentName", SqlDbType.VarChar, 255)).Value = match.TournamentName;
            cmd.Parameters.Add(new SqlParameter("@TeamOneName", SqlDbType.VarChar, 255)).Value = match.TeamOneName;
            cmd.Parameters.Add(new SqlParameter("@TeamTwoName", SqlDbType.VarChar, 255)).Value = match.TeamTwoName;
            cmd.Parameters.Add(new SqlParameter("@MatchDate", SqlDbType.DateTime)).Value = match.Date;
            cmd.Parameters.Add(new SqlParameter("@ScoreOne", SqlDbType.Int)).Value = match.ScoreOne;
            cmd.Parameters.Add(new SqlParameter("@ScoreTwo", SqlDbType.Int)).Value = match.ScoreTwo;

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
        /// Created: 2025/04/30
        /// 
        /// Selects all matches within the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <returns> A list of matches </returns> 
        public List<MatchVM> SelectAllMatches()
        {
            List<MatchVM> matches = new List<MatchVM>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_matches", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    MatchVM e = new MatchVM();
                    e.MatchID = r.GetInt32(0);
                    e.LocationID = r.GetInt32(1);
                    e.TournamentID = r.GetInt32(2);
                    e.TeamOne = r.GetInt32(3);
                    e.TeamTwo = r.GetInt32(4);
                    e.Date = r.GetDateTime(5);
                    e.ScoreOne = r.GetInt32(6);
                    e.ScoreTwo = r.GetInt32(7);
                    e.LocationName = r.GetString(8);
                    e.TournamentName = r.GetString(9);
                    e.TeamOneName = r.GetString(10);
                    e.TeamTwoName = r.GetString(11);

                    matches.Add(e);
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
            return matches;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/30
        /// 
        /// Selects all matches within a specific team in the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="teamId">The team id </param>
        /// <returns> A list of matches </returns> 
        public List<MatchVM> SelectAllMatchesByTeamID(int teamId)
        {
            List<MatchVM> matches = new List<MatchVM>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_matches_by_teamid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@TeamID", SqlDbType.Int);
            cmd.Parameters[0].Value = teamId;

            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    MatchVM e = new MatchVM();
                    e.MatchID = r.GetInt32(0);
                    e.LocationID = r.GetInt32(1);
                    e.TournamentID = r.GetInt32(2);
                    e.TeamOne = r.GetInt32(3);
                    e.TeamTwo = r.GetInt32(4);
                    e.Date = r.GetDateTime(5);
                    e.ScoreOne = r.GetInt32(6);
                    e.ScoreTwo = r.GetInt32(7);
                    e.LocationName = r.GetString(8);
                    e.TournamentName = r.GetString(9);
                    e.TeamOneName = r.GetString(10);
                    e.TeamTwoName = r.GetString(11);

                    matches.Add(e);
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
            return matches;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/30
        /// 
        /// Selects a match by a MatchID within the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="matchId">The team id </param>
        /// <returns> A match object </returns> 
        public MatchVM SelectMatchByMatchID(int matchId)
        {
            MatchVM match = new MatchVM();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_matches_by_matchid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@MatchID", SqlDbType.Int);
            cmd.Parameters[0].Value = matchId;

            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();

                if (r.HasRows)
                {
                    while (r.Read())
                    {
                        match.MatchID = r.GetInt32(0);
                        match.LocationID = r.GetInt32(1);
                        match.TournamentID = r.GetInt32(2);
                        match.TeamOne = r.GetInt32(3);
                        match.TeamTwo = r.GetInt32(4);
                        match.Date = r.GetDateTime(5);
                        match.ScoreOne = r.GetInt32(6);
                        match.ScoreTwo = r.GetInt32(7);
                        match.LocationName = r.GetString(8);
                        match.TournamentName = r.GetString(9);
                        match.TeamOneName = r.GetString(10);
                        match.TeamTwoName = r.GetString(11);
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
            return match;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/30
        /// 
        /// Updates the current match selected
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="oldMatch">The old match details </param>
        /// <param name="newMatch">The new match details</param>
        /// <returns> Rows updated </returns> 
        public int UpdateMatchByMatchID(MatchVM oldMatch, MatchVM newMatch)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_match_by_matchid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MatchID", oldMatch.MatchID);
            cmd.Parameters.AddWithValue("@OldLocationName", oldMatch.LocationName);
            cmd.Parameters.AddWithValue("@OldTournamentName", oldMatch.TournamentName);
            cmd.Parameters.AddWithValue("@OldTeamOneName", oldMatch.TeamOneName);
            cmd.Parameters.AddWithValue("@OldTeamTwoName", oldMatch.TeamTwoName);
            cmd.Parameters.AddWithValue("@OldMatchDate", oldMatch.Date);
            cmd.Parameters.AddWithValue("@OldScoreOne", oldMatch.ScoreOne);
            cmd.Parameters.AddWithValue("@OldScoreTwo", oldMatch.ScoreTwo);
            cmd.Parameters.AddWithValue("@NewLocationName", newMatch.LocationName);
            cmd.Parameters.AddWithValue("@NewTournamentName", newMatch.TournamentName);
            cmd.Parameters.AddWithValue("@NewTeamOneName", newMatch.TeamOneName);
            cmd.Parameters.AddWithValue("@NewTeamTwoName", newMatch.TeamTwoName);
            cmd.Parameters.AddWithValue("@NewMatchDate", newMatch.Date);
            cmd.Parameters.AddWithValue("@NewScoreOne", newMatch.ScoreOne);
            cmd.Parameters.AddWithValue("@NewScoreTwo", newMatch.ScoreTwo);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new ArgumentException("Match data not found. Did you update somewhere else?");
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
    }
}
