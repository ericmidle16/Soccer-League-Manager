using DataDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface ILocationManager
    {
        List<Location> GetAllLocations();
        Location GetLocationByLocationID(int locationtId);
        bool UpdateLocation(Location oldLocation, Location newLocation);
        bool AddLocation(Location location);
        bool DeleteLocationByLocationID(int locationId);
    }
}
