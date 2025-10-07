/// <summary>
/// Creator:  Eric Idle
/// Created:  2025/04/16
/// Summary:  The controller for position types
/// 
/// Last Updated By:
/// Last Updated:
/// What Was Changed:
/// </summary>
using LogicLayer;
using DataDomain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace SoccerMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PositionTypeController : Controller
    {
        IPositionTypeManager _positionTypeManager = new PositionTypeManager();
        // GET: PositionTypeController
        public ActionResult Index()
        {
            List<PositionType> positionTypes = _positionTypeManager.GetAllPositionTypes();
            return View(positionTypes);
        }

        // GET: PositionTypeController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: PositionTypeController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PositionTypeController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PositionTypeController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PositionTypeController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PositionTypeController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PositionTypeController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
