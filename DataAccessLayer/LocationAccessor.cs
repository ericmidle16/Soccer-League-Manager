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
    public class LocationAccessor : ILocationAccessor
    {

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/25
        /// 
        /// Deleting a Location record
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="locationId">The id of the location object </param>
        /// <returns> Rows deleted </returns> 
        public bool DeactivateLocationByLocationID(int locationId)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_delete_location_by_locationid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@LocationID", SqlDbType.Int)).Value = locationId;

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
        /// Created: 2025/04/25
        /// 
        /// Inserting a new Location record
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="location">The new location object </param>
        /// <returns> Rows added </returns> 
        public bool InsertLocation(Location location)
        {
            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_insert_location", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@Name", SqlDbType.VarChar, 255)).Value = location.Name;
            cmd.Parameters.Add(new SqlParameter("@City", SqlDbType.VarChar, 255)).Value = location.City;
            cmd.Parameters.Add(new SqlParameter("@State", SqlDbType.VarChar, 255)).Value = location.State;
            cmd.Parameters.Add(new SqlParameter("@Country", SqlDbType.VarChar, 255)).Value = location.Country;
            cmd.Parameters.Add(new SqlParameter("@Description", SqlDbType.VarChar, 255)).Value = location.Description;
            cmd.Parameters.Add(new SqlParameter("@Active", SqlDbType.Bit)).Value = location.Active;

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
        /// Created: 2025/04/25
        /// 
        /// Selects all locations within the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <returns> A list of Locations </returns> 
        public List<Location> SelectAllLocations()
        {
            List<Location> locations = new List<Location>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_locations", conn);
            cmd.CommandType = CommandType.StoredProcedure;


            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    Location t = new Location();
                    t.LocationID = r.GetInt32(0);
                    t.Name = r.GetString(1);
                    t.City = r.GetString(2);
                    t.State = r.GetString(3);
                    t.Country = r.GetString(4);
                    t.Description = r.GetString(5);
                    t.Active = r.GetBoolean(6);

                    locations.Add(t);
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

            return locations;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/25
        /// 
        /// Selects a location by a LocationId within the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="locationId">The id of the location object </param>
        /// <returns> A location object </returns> 
        public Location SelectLocationByLocationID(int locationId)
        {
            Location location = new Location();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_location_by_locationid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@LocationID", SqlDbType.Int).Value = locationId;

            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();

                if (r.HasRows)
                {
                    while (r.Read())
                    {
                        location.LocationID = r.GetInt32(0);
                        location.Name = r.GetString(1);
                        location.City = r.GetString(2);
                        location.State = r.GetString(3);
                        location.Country = r.GetString(4);
                        location.Description = r.GetString(5);
                        location.Active = r.GetBoolean(6);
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

            return location;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/25
        /// 
        /// Updates the current location selected
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <param name="oldLocation">The old Location details </param>
        /// <param name="newLocation">The new Location details</param>
        /// <returns> Rows updated </returns> 
        public int UpdateLocationByLocationID(Location oldLocation, Location newLocation)
        {
            int result = 0;

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_update_location_by_locationid", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@LocationID", oldLocation.LocationID);
            cmd.Parameters.AddWithValue("@OldName", oldLocation.Name);
            cmd.Parameters.AddWithValue("@OldCity", oldLocation.City);
            cmd.Parameters.AddWithValue("@OldState", oldLocation.State);
            cmd.Parameters.AddWithValue("@OldCountry", oldLocation.Country);
            cmd.Parameters.AddWithValue("@OldDescription", oldLocation.Description);
            cmd.Parameters.AddWithValue("@OldActive", oldLocation.Active);
            cmd.Parameters.AddWithValue("@NewName", newLocation.Name);
            cmd.Parameters.AddWithValue("@NewCity", newLocation.City);
            cmd.Parameters.AddWithValue("@NewState", newLocation.State);
            cmd.Parameters.AddWithValue("@NewCountry", newLocation.Country);
            cmd.Parameters.AddWithValue("@NewDescription", newLocation.Description);
            cmd.Parameters.AddWithValue("@NewActive", newLocation.Active);

            try
            {
                conn.Open();
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                throw new ArgumentException("Location data not found. Did you update somewhere else?");
            }
            finally
            {
                conn.Close();
            }

            return result;
        }
    }
}
