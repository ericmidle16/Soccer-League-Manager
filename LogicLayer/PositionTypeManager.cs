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
    public class PositionTypeManager : IPositionTypeManager
    {
        private IPositionTypeAccessor _positionTypeAccessor;

        public PositionTypeManager()
        {
            _positionTypeAccessor = new PositionTypeAccessor();
        }
        public PositionTypeManager(IPositionTypeAccessor positionTypeAccessor)
        {
            _positionTypeAccessor = positionTypeAccessor;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to grab all PositionTypes
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// </remarks>
        public List<PositionType> GetAllPositionTypes()
        {
            List<PositionType> positionTypes = null;

            try
            {
                positionTypes = _positionTypeAccessor.SelectAllPositionTypes();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Position types not available", ex);
            }
            return positionTypes;
        }
    }
}
