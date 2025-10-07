/// <summary>
/// Creator: Eric Idle
/// Created: 2025/04/16
/// 
/// The interface for Position Accessors
/// 
/// </summary>
///
/// <remarks>
/// Updater Name: Eric
/// Updated: 2025/04/21
///     Added more CRUD functions
/// </remarks>
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
    public interface IPositionAccessor
    {
        List<Position> SelectAllPositions();
        Position SelectPositionByPositionID(int positionId);
        int UpdatePositionByPositionID(Position oldPosition, Position newPosition);
        bool InsertPosition(Position position);
        bool DeactivatePositiontByPositionID(int positionId);
    }
}
