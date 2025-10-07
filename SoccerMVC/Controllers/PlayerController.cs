/// <summary>
/// Creator:  Eric Idle
/// Created:  2025/04/16
/// Summary:  The controller for players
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
using System.Numerics;

namespace SoccerMVC.Controllers
{
    public class PlayerController : Controller
    {
        IPlayerManager _playerManager = new PlayerManager();
        // GET: PlayerController
        public ActionResult PlayersOnTeam(int teamId, string teamName)
        {
            List<PlayerVM> players = _playerManager.GetAllPlayersByTeamID(teamId);
            ViewBag.TeamName = teamName;
            ViewBag.TeamID = teamId;
            return View(players);
        }

        // GET: PlayerController/Details/5
        public ActionResult Details(int teamId, int playerId, string teamName)
        {
            PlayerVM player = _playerManager.GetPlayerByTeamIDPlayerID(teamId, playerId);
            ViewBag.PlayerID = playerId;
            ViewBag.TeamID = teamId;
            ViewBag.TeamName = teamName;
            return View(player);
        }

        // GET: PlayerController/Create
        public ActionResult Create(int teamId, string teamName)
        {
            var player = new Player();
            player.TeamID = teamId;
            ViewBag.TeamID = teamId;
            ViewBag.TeamName = teamName;
            populateDropDowns();
            return View();
        }

        // POST: PlayerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Player player, string teamName)
        {
            try
            {
                if (player.GivenName == null)
                {
                    ModelState.AddModelError("GivenName", "Pick a proper name.");
                }
                if (player.FamilyName == null)
                {
                    ModelState.AddModelError("FamilyName", "Pick a proper name.");
                }

                if (player.Age == null || player.Age <= 0)
                {
                    ModelState.AddModelError("Age", "Pick a valid age.");
                }

                if (player.JerseyNumber.Length > 3)
                {
                    ModelState.AddModelError("JerseyNumber", "Too long, must be 3 characters or less.");
                }

                if (!int.TryParse(player.JerseyNumber, out _))
                {
                    ModelState.AddModelError("JerseyNumber", "Jersey Number must be a valid number.");
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.TeamID = player.TeamID;
                    ViewBag.TeamName = teamName;
                    populateDropDowns();
                    return View(player);
                }

                _playerManager.AddPlayerByTeamID(player);
                return RedirectToAction("PlayersOnTeam", "Player", new { teamId = player.TeamID, teamName = ViewBag.TeamName });
            }
            catch
            {
                return View();
            }
        }

        // GET: PlayerController/Edit/5
        public ActionResult Edit(int teamId, int playerId, string teamName)
        {
            PlayerVM player = _playerManager.GetPlayerByTeamIDPlayerID(teamId, playerId);
            ViewBag.PlayerID = playerId;
            ViewBag.TeamID = teamId;
            ViewBag.TeamName = teamName;
            populateDropDowns();
            return View(player);
        }

        // POST: PlayerController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Player player, string teamName)
        {
            try
            {
                if (player.GivenName == null)
                {
                    ModelState.AddModelError("GivenName", "Pick a proper name.");
                }
                if (player.FamilyName == null)
                {
                    ModelState.AddModelError("FamilyName", "Pick a proper name.");
                }

                if (player.Age == null || player.Age <= 0)
                {
                    ModelState.AddModelError("Age", "Pick a valid age.");
                }

                if (player.JerseyNumber.Length > 3)
                {
                    ModelState.AddModelError("JerseyNumber", "Too long, must be 3 characters or less.");
                }

                if (!int.TryParse(player.JerseyNumber, out _))
                {
                    ModelState.AddModelError("JerseyNumber", "Jersey Number must be a valid number.");
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.TeamID = player.TeamID;
                    ViewBag.TeamName = teamName;
                    populateDropDowns();
                    return View(player);
                }

                Player oldPlayer = _playerManager.GetPlayerByTeamIDPlayerID(player.TeamID, player.PlayerID);
                bool checkPlayer = _playerManager.UpdatePlayerByTeamIDPlayerID(oldPlayer, player);
                return RedirectToAction("PlayersOnTeam", "Player", new { teamId = player.TeamID, teamName = ViewBag.TeamName });
            }
            catch
            {
                return View();
            }
        }

        // GET: PlayerController/Delete/5
        public ActionResult Delete(int teamId, int playerId, string teamName)
        {
            Player player = _playerManager.GetPlayerByTeamIDPlayerID(teamId, playerId);
            ViewBag.PlayerID = playerId;
            ViewBag.TeamID = teamId;
            ViewBag.TeamName = teamName;
            return View(player);
        }

        // POST: PlayerController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int teamId, int playerId, string teamName, Player player)
        {
            try
            {
                ViewBag.TeamName = teamName;
                bool success = _playerManager.DeletePlayerByTeamIDPlayerID(teamId, playerId);

                if (!success)
                {
                    throw new ArgumentException("Deletion Failed");
                }

                return RedirectToAction("PlayersOnTeam", "Player", new { teamId = teamId, teamName = teamName });
            }
            catch
            {
                return View(player);
            }
        }

        private void populateDropDowns()
        {
            List<string> positions = new List<string>
            {
                "Goalie", "Left Back", "Right Back", "Center Back", "Left Midfielder", "Right Midfielder", "Center Midfielder",
                "Left Winger", "Right Winger", "Striker"
            };

            List<string> positionTypes = new List<string>
            {
                "Defensive", "Offensive", "N/A"
            };

            ViewBag.Positions = positions;
            ViewBag.PositionTypes = positionTypes;
        }
    }
}
