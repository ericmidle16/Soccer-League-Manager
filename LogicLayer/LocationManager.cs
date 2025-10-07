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
    public class LocationManager : ILocationManager
    {
        private ILocationAccessor _locationAccessor;

        public LocationManager()
        {
            _locationAccessor = new LocationAccessor();
        }
        public LocationManager(ILocationAccessor locationAccessor)
        {
            _locationAccessor = locationAccessor;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/25
        /// 
        /// This is to add a new Location
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="location"/>
        /// </remarks>
        public bool AddLocation(Location location)
        {
            try
            {
                _locationAccessor.InsertLocation(location);
            }
            catch (Exception ex)
            {
                throw new Exception("Location not added.", ex);
            }
            return true;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/25
        /// 
        /// This is to delete a Location
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// </remarks>
        public bool DeleteLocationByLocationID(int locationId)
        {
            try
            {
                return _locationAccessor.DeactivateLocationByLocationID(locationId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/25
        /// 
        /// This is to grab all Locations
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// </remarks>
        public List<Location> GetAllLocations()
        {
            List<Location> locations = null;

            try
            {
                locations = _locationAccessor.SelectAllLocations();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Location list not available", ex);
            }
            return locations;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/25
        /// 
        /// This is to grab a specific Location
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="locationtId"/>
        /// </remarks>
        public Location GetLocationByLocationID(int locationtId)
        {
            Location location = null;

            try
            {
                location = _locationAccessor.SelectLocationByLocationID(locationtId);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Location not available.", ex);
            }
            return location;
        }

        /// <summary>
        /// Eric Idle
        /// Created: 2025/04/16
        /// 
        /// This is to update Location details
        /// </summary>
        ///
        /// <remarks>
        /// Updater Name
        /// Updated: yyyy/mm/dd 
        /// example:
        /// <paramref name="oldLocation"/>
        /// <paramref name="newLocation"/>
        /// </remarks>
        public bool UpdateLocation(Location oldLocation, Location newLocation)
        {
            bool result = false;
            try
            {
                result = (1 == _locationAccessor.UpdateLocationByLocationID(oldLocation, newLocation));
                if (!result)
                {
                    throw new ApplicationException("Duplicate Location records found.");
                }
            }
            catch (Exception ex)
            {

                throw new ApplicationException(ex.Message);
            }
            return result;
        }
    }
}
