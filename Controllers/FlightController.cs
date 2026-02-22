using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq; 
using Flight.Models;

namespace Flight.Controllers
{
    public class FlightController : Controller
    {
        private readonly FlightContext _context;

        public FlightController(FlightContext context)
        {
            _context = context;
        }

        // ==========================
        // INDEX (VIEW ALL FLIGHTS)
        // ==========================
        public IActionResult Index()
        {
            var flights = _context.Flights
                                  .OrderBy(f => f.Date)
                                  .ToList();
            return View(flights);
        }

        // ==========================
        // CREATE (GET)
        // ==========================
        public IActionResult Create()
        {
            ViewBag.Action = "Create";
            return View("AddEdit", new FlightModel());
        }

        // ==========================
        // CREATE (POST)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FlightModel flight)
        {
            if (ModelState.IsValid)
            {
                _context.Flights.Add(flight);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Action = "Create";
            return View("AddEdit", flight);
        }

        // ==========================
        // EDIT (GET)
        // ==========================
        public IActionResult Edit(int? id, string slug)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flight = _context.Flights.Find(id);

            if (flight == null)
            {
                return NotFound();
            }

            ViewBag.Action = "Edit";
            return View("AddEdit", flight);
        }

        // ==========================
        // EDIT (POST)
        // ==========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(FlightModel flight)
        {
            if (ModelState.IsValid)
            {
                _context.Flights.Update(flight);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Action = "Edit";
            return View("AddEdit", flight);
        }

        // ==========================
        // DELETE (GET - CONFIRMATION PAGE)
        // ==========================
        public IActionResult Delete(int? id, string slug)
        {
            if (id == null)
            {
                return NotFound();
            }

            var flight = _context.Flights.Find(id);

            if (flight == null)
            {
                return NotFound();
            }

            return View(flight);
        }

        // ==========================
        // DELETE (POST)
        // ==========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var flight = _context.Flights.Find(id);

            if (flight != null)
            {
                _context.Flights.Remove(flight);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}