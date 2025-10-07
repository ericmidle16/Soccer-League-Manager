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
    public class PositionTypeAccessor : IPositionTypeAccessor
    {

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Selects all position types within the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <returns> A list of position types </returns> 
        public List<PositionType> SelectAllPositionTypes()
        {
            List<PositionType> positionTypes = new List<PositionType>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_positiontypes", conn);
            cmd.CommandType = CommandType.StoredProcedure;


            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    PositionType t = new PositionType();
                    t.PositionTypeID = r.GetString(0);
                    t.Description = r.GetString(1);

                    positionTypes.Add(t);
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

            return positionTypes;
        }
    }
}
