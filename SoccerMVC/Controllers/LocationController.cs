/// <summary>
/// Creator:  Eric Idle
/// Created:  2025/04/16
/// Summary:  The controller for locations
/// 
/// Last Updated By:
/// Last Updated:
/// What Was Changed:
/// </summary>
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LogicLayer;
using DataDomain;
using Microsoft.AspNetCore.Authorization;

namespace SoccerMVC.Controllers
{
    public class LocationController : Controller
    {
        ILocationManager _locationManager = new LocationManager();

        // GET: LocationController
        public ActionResult Index()
        {
            List<Location> locations = _locationManager.GetAllLocations();
            return View(locations);
        }

        // GET: LocationController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        // GET: LocationController/Create
        public ActionResult Create()
        {
            var location = new Location();
            populateDropDowns();
            return View(location);
        }

        // POST: LocationController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Location location)
        {
            try
            {
                if (location.Name == null)
                {
                    ModelState.AddModelError("Name", "Pick a proper name.");
                }
                if (location.City == null)
                {
                    ModelState.AddModelError("City", "Pick a proper City.");
                }
                if (location.Country == null)
                {
                    ModelState.AddModelError("Country", "Pick a proper Country.");
                }
                if (location.Description == null)
                {
                    ModelState.AddModelError("Description", "Describe the location.");
                }

                if (!ModelState.IsValid)
                {
                    populateDropDowns();
                    return View(location);
                }

                _locationManager.AddLocation(location);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        [Authorize(Roles = "Admin")]
        // GET: LocationController/Edit/5
        public ActionResult Edit(int id)
        {
            var tournamentId = _locationManager.GetLocationByLocationID(id);
            populateDropDowns();
            return View(tournamentId);
        }

        // POST: LocationController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Location location)
        {
            try
            {
                if (location.Name == null)
                {
                    ModelState.AddModelError("Name", "Pick a proper name.");
                }
                if (location.City == null)
                {
                    ModelState.AddModelError("City", "Pick a proper City.");
                }
                if (location.Country == null)
                {
                    ModelState.AddModelError("Country", "Pick a proper Country.");
                }
                if (location.Description == null)
                {
                    ModelState.AddModelError("Description", "Describe the location.");
                }

                if (!ModelState.IsValid)
                {
                    populateDropDowns();
                    return View(location);
                }

                Location oldLocation = _locationManager.GetLocationByLocationID(location.LocationID);
                bool checkLocation = _locationManager.UpdateLocation(oldLocation, location);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        [Authorize(Roles = "Admin")]
        // GET: LocationController/Delete/5
        public ActionResult Delete(int id)
        {
            Location location = _locationManager.GetLocationByLocationID(id);

            return View(location);
        }

        // POST: LocationController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Location location)
        {
            try
            {
                bool success = _locationManager.DeleteLocationByLocationID(id);

                if (!success)
                {
                    throw new ArgumentException("Deletion Failed");
                }

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(location);
            }
        }

        private void populateDropDowns()
        {
            List<string> states = new List<string>
            {
                "Alabama", "Alaska", "Arizona", "Arkansas", "California", "Colorado", "Connecticut",
                "Delaware", "Florida", "Georgia", "Hawaii", "Idaho", "Illinois", "Indiana", "Iowa",
                "Kansas", "Kentucky", "Louisiana", "Maine", "Maryland", "Massachusetts", "Michigan",
                "Minnesota", "Mississippi", "Missouri", "Montana", "Nebraska", "Nevada", "New Hampshire",
                "New Jersey", "New Mexico", "New York", "North Carolina", "North Dakota", "Ohio",
                "Oklahoma", "Oregon", "Pennsylvania", "Rhode Island", "South Carolina", "South Dakota",
                "Tennessee", "Texas", "Utah", "Vermont", "Virginia", "Washington", "West Virginia",
                "Wisconsin", "Wyoming"
            };

            ViewBag.States = states;
        }
    }
}
