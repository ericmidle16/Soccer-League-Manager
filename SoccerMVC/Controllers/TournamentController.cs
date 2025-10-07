/// <summary>
/// Creator:  Eric Idle
/// Created:  2025/04/16
/// Summary:  The controller for tournaments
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
    public class TournamentController : Controller
    {
        ITournamentManager _tournamentManager = new TournamentManager();
        // GET: TournamentController
        public ActionResult Index()
        {
            List<Tournament> tournaments = _tournamentManager.GetAllTournaments();
            return View(tournaments);
        }

        // GET: TournamentController/Details/5
        public ActionResult Details(int id)
        {
            var tournament = _tournamentManager.GetTournamentByTournamentID(id);
            return View(tournament);
        }

        [Authorize(Roles = "Admin")]
        // GET: TournamentController/Create
        public ActionResult Create()
        {
            var tournament = new Tournament();
            return View(tournament);
        }

        // POST: TournamentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Tournament tournament)
        {
            try
            {
                if (tournament.Name == null)
                {
                    ModelState.AddModelError("Name", "Pick a proper name.");
                }
                if (tournament.Description == null)
                {
                    ModelState.AddModelError("Description", "Describe the tournament.");
                }

                if (!ModelState.IsValid)
                {
                    return View(tournament);
                }

                _tournamentManager.AddTournament(tournament);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        [Authorize(Roles = "Admin")]
        // GET: TournamentController/Edit/5
        public ActionResult Edit(int id)
        {
            var tournamentId = _tournamentManager.GetTournamentByTournamentID(id);
            return View(tournamentId);
        }

        // POST: TournamentController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Tournament tournament)
        {
            try
            {
                if (tournament.Name == null)
                {
                    ModelState.AddModelError("Name", "Pick a proper name.");
                }
                if (tournament.Description == null)
                {
                    ModelState.AddModelError("Description", "Describe the tournament.");
                }

                if (!ModelState.IsValid)
                {
                    return View(tournament);
                }

                Tournament oldTournament = _tournamentManager.GetTournamentByTournamentID(tournament.TournamentID);
                bool checkTournament = _tournamentManager.UpdateTournament(oldTournament, tournament);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        [Authorize(Roles = "Admin")]
        // GET: TournamentController/Delete/5
        public ActionResult Delete(int id)
        {
            Tournament tournament = _tournamentManager.GetTournamentByTournamentID(id);

            return View(tournament);
        }

        // POST: TournamentController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Tournament tournament)
        {
            try
            {
                bool success = _tournamentManager.DeleteTournamentByTournamentID(id);

                if (!success)
                {
                    throw new ArgumentException("Deletion Failed");
                }

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(tournament);
            }
        }
    }
}
