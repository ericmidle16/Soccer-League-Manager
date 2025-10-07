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
    public class PositionManager : IPositionManager
    {
        private IPositionAccessor _positionAccessor;

        public PositionManager()
        {
            _positionAccessor = new PositionAccessor();
        }
        public PositionManager(IPositionAccessor positionAccessor)
        {
            _positionAccessor = positionAccessor;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to grab all Positions
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// </remarks>
        public List<Position> GetAllPositions()
        {
            List<Position> positions = null;

            try
            {
                positions = _positionAccessor.SelectAllPositions();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Positions not available", ex);
            }
            return positions;
        }
    }
}
