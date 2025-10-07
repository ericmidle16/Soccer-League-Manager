/// <summary>
/// Creator: Eric Idle
/// Created: 2025/04/25
/// 
/// The interface for Position Accessors
/// 
/// </summary>
///
/// <remarks>
/// Updater Name:
/// Updated:
/// </remarks>
using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInterfaces
{
    public interface ILocationAccessor
    {
        List<Location> SelectAllLocations();
        Location SelectLocationByLocationID(int locationId);
        int UpdateLocationByLocationID(Location oldLocation, Location newLocation);
        bool InsertLocation(Location location);
        bool DeactivateLocationByLocationID(int locationId);
    }
}
