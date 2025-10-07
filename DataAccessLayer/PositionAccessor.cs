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
    public class PositionAccessor : IPositionAccessor
    {
        public bool DeactivatePositiontByPositionID(int positionId)
        {
            throw new NotImplementedException();
        }

        public bool InsertPosition(Position position)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// Selects all positions within the database
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name:
        /// Updated:
        /// </remarks>
        /// <returns> A list of Positions </returns> 
        public List<Position> SelectAllPositions()
        {
            List<Position> positions = new List<Position>();

            var conn = DBConnection.GetConnection();
            var cmd = new SqlCommand("sp_select_all_positions", conn);
            cmd.CommandType = CommandType.StoredProcedure;


            try
            {
                conn.Open();
                var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    Position t = new Position();
                    t.PositionID = r.GetString(0);
                    t.Description = r.GetString(1);
                    positions.Add(t);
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

            return positions;
        }

        public Position SelectPositionByPositionID(int positionId)
        {
            throw new NotImplementedException();
        }

        public int UpdatePositionByPositionID(Position oldPosition, Position newPosition)
        {
            throw new NotImplementedException();
        }
    }
}
