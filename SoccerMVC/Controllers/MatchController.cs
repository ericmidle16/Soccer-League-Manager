/// <summary>
/// Creator:  Eric Idle
/// Created:  2025/04/30
/// Summary:  The controller for matches
/// 
/// Last Updated By:
/// Last Updated:
/// What Was Changed:
/// </summary>
/// using LogicLayer;
using DataDomain;
using LogicLayer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SoccerMVC.Controllers
{
    public class MatchController : Controller
    {
        IMatchManager _matchManager = new MatchManager();
        ITeamManager _teamManager = new TeamManager();
        ITournamentManager _tournamentManager = new TournamentManager();
        ILocationManager _locationManager = new LocationManager();

        // GET: MatchController
        public ActionResult AdminMatchIndex()
        {
            List<MatchVM> matches = _matchManager.GetAllMatches();
            return View(matches);
        }

        public ActionResult CoachMatchIndex(int teamId, string teamName)
        {
            List<MatchVM> matches = _matchManager.GetAllMatchesByTeamID(teamId);
            ViewBag.TeamName = teamName;
            ViewBag.TeamID = teamId;
            return View(matches);
        }

        // GET: MatchController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MatchController/Create
        public ActionResult Create()
        {
            var match = new MatchVM();
            populateDropDowns();
            return View(match);
        }

        // POST: MatchController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MatchVM match)
        {
            try
            {
                if (match.ScoreOne == null || match.ScoreOne < 0)
                {
                    ModelState.AddModelError("ScoreOne", "Put a positive integer.");
                }

                if (match.ScoreTwo == null || match.ScoreTwo < 0)
                {
                    ModelState.AddModelError("ScoreTwo", "Put a positive integer.");
                }

                if (!ModelState.IsValid)
                {
                    populateDropDowns();
                    return View(match);
                }

                _matchManager.AddMatch(match);
                return RedirectToAction(nameof(AdminMatchIndex));
            }
            catch
            {
                return View();
            }
        }

        // GET: MatchController/Edit/5
        public ActionResult Edit(int id)
        {
            var matchId = _matchManager.GetMatchByMatchID(id);
            populateDropDowns();
            return View(matchId);
        }

        // POST: MatchController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MatchVM match)
        {
            try
            {
                if (match.ScoreOne == null || match.ScoreOne < 0)
                {
                    ModelState.AddModelError("ScoreOne", "Put a positive integer.");
                }

                if (match.ScoreTwo == null || match.ScoreTwo < 0)
                {
                    ModelState.AddModelError("ScoreTwo", "Put a positive integer.");
                }

                if (!ModelState.IsValid)
                {
                    populateDropDowns();
                    return View(match);
                }

                MatchVM oldMatch = _matchManager.GetMatchByMatchID(match.MatchID);
                bool checkMatch = _matchManager.UpdateMatch(oldMatch, match);
                return RedirectToAction("AdminMatchIndex", "Match");
            }
            catch
            {
                return View();
            }
        }

        // GET: MatchController/Delete/5
        public ActionResult Delete(int id)
        {
            MatchVM match = _matchManager.GetMatchByMatchID(id);
            return View(match);
        }

        // POST: MatchController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, MatchVM match)
        {
            try
            {
                bool success = _matchManager.DeleteMatchByMatchID(id);

                if (!success)
                {
                    throw new ArgumentException("Deletion Failed");
                }

                return RedirectToAction("AdminMatchIndex", "Match");
            }
            catch
            {
                return View(match);
            }
        }

        private void populateDropDowns()
        {
            List<string> teams = _teamManager.GetAllTeams()
                                                 .Select(t => t.Name)
                                                 .ToList();
            List<string> tournaments = _tournamentManager.GetAllTournaments()
                                                 .Select(t => t.Name)
                                                 .ToList();
            List<string> locations = _locationManager.GetAllLocations()
                                                 .Select(t => t.Name)
                                                 .ToList();

            ViewBag.Teams = teams;
            ViewBag.Tournaments = tournaments;
            ViewBag.Locations = locations;
        }
    }
}
