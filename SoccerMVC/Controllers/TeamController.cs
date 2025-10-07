/// <summary>
/// Creator:  Eric Idle
/// Created:  2025/04/16
/// Summary:  The controller for teams
/// 
/// Last Updated By:
/// Last Updated:
/// What Was Changed:
/// </summary>
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LogicLayer;
using DataDomain;
using Microsoft.CodeAnalysis;
using Microsoft.Build.Evaluation;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;

namespace SoccerMVC.Controllers
{
    public class TeamController : Controller
    {
        ITeamManager _teamManager = new TeamManager();
        
        // GET: TeamController
        public ActionResult Index()
        {
            List<Team> teams = _teamManager.GetAllTeams();
            return View(teams);
        }

        // GET: TeamController/Details/5
        public ActionResult Details(int id)
        {
            var team = _teamManager.GetTeamByTeamID(id);
            return View(team);
        }

        // GET: TeamController/Create
        public ActionResult Create()
        {
            var team = new Team();
            team.UserID = 1000001;
            ViewBag.UserID = 1000001;
            populateDropDowns();
            return View(team);
        }

        // POST: TeamController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Team team)
        {
            try
            {
                if (team.Name == null)
                {
                    ModelState.AddModelError("Name", "Pick a proper name.");
                }

                if (team.City == null)
                {
                    ModelState.AddModelError("City", "Pick a city.");
                }

                if (!ModelState.IsValid)
                {
                    populateDropDowns();
                    return View(team);
                }

                _teamManager.AddTeam(team);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        [Authorize(Roles = "Admin")]
        // GET: TeamController/Edit/5
        public ActionResult Edit(int id)
        {
            var teamId = _teamManager.GetTeamByTeamID(id);
            populateDropDowns();
            return View(teamId);
        }

        // POST: TeamController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Team team)
        {
            try
            {
                if (team.Name == null)
                {
                    ModelState.AddModelError("Name", "Pick a proper name.");
                }

                if (team.City == null)
                {
                    ModelState.AddModelError("City", "Pick a city.");
                }

                if (!ModelState.IsValid)
                {
                    populateDropDowns();
                    return View(team);
                }
                
                Team oldTeam = _teamManager.GetTeamByTeamID(team.TeamID);
                bool checkTeam = _teamManager.UpdateTeam(oldTeam, team);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        [Authorize(Roles = "Admin")]
        // GET: TeamController/Delete/5
        public ActionResult Delete(int id)
        {
            Team team = _teamManager.GetTeamByTeamID(id);
            return View(team);
        }

        // POST: TeamController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Team team)
        {
            try
            {
                bool success = _teamManager.DeleteTeamByTeamID(id);

                if (!success)
                {
                    throw new ArgumentException("Deletion Failed");
                }
                
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(team);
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

            List<string> countries = new List<string>
            {
                "USA"
            };

            ViewBag.Countries = countries;
            ViewBag.States = states;
        }
    }
}
