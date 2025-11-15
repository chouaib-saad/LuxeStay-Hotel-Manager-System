using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HotelApp.Models;

namespace HotelApp.Controllers
{
    public class ReservationsController : Controller
    {
        private readonly hoteldbContext _context;

        public ReservationsController(hoteldbContext context)
        {
            _context = context;
        }

        // GET: Reservations
        public async Task<IActionResult> Index()
        {
            var reservations = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre)
                .ToListAsync();
            return View(reservations);
        }

        // GET: Reservations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null) return NotFound();

            return View(reservation);
        }

        // GET: Reservations/Create
        public IActionResult Create()
        {
            PopulateClientsAndChambres();
            return View();
        }

        // POST: Reservations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ClientId,ChambreId,CheckIn,CheckOut,TotalPrice")] Reservation reservation)
        {
            if (reservation.CheckOut < reservation.CheckIn)
            {
                ModelState.AddModelError("CheckOut", "Check-out date must be after or equal to check-in date.");
            }

            if (ModelState.IsValid)
            {
                reservation.CreatedAt = System.DateTime.UtcNow;
                _context.Add(reservation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateClientsAndChambres(reservation.ClientId, reservation.ChambreId);
            return View(reservation);
        }

        // GET: Reservations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation == null) return NotFound();
            PopulateClientsAndChambres(reservation.ClientId, reservation.ChambreId);
            return View(reservation);
        }

        // POST: Reservations/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ClientId,ChambreId,CheckIn,CheckOut,TotalPrice,CreatedAt")] Reservation reservation)
        {
            if (id != reservation.Id) return NotFound();

            if (reservation.CheckOut < reservation.CheckIn)
            {
                ModelState.AddModelError("CheckOut", "Check-out date must be after or equal to check-in date.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationExists(reservation.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateClientsAndChambres(reservation.ClientId, reservation.ChambreId);
            return View(reservation);
        }

        // GET: Reservations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var reservation = await _context.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (reservation == null) return NotFound();

            return View(reservation);
        }

        // POST: Reservations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservation = await _context.Reservations.FindAsync(id);
            if (reservation != null)
            {
                _context.Reservations.Remove(reservation);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private void PopulateClientsAndChambres(object? selectedClient = null, object? selectedChambre = null)
        {
            var clients = _context.Clients.OrderBy(c => c.FirstName).ThenBy(c => c.LastName)
                .Select(c => new { c.Id, Name = c.FirstName + " " + c.LastName }).ToList();
            ViewBag.Clients = new SelectList(clients, "Id", "Name", selectedClient);

            var chambres = _context.Chambres.OrderBy(c => c.RoomNumber)
                .Select(c => new { c.Id, Name = c.RoomNumber + " (" + c.Type + ")" }).ToList();
            ViewBag.Chambres = new SelectList(chambres, "Id", "Name", selectedChambre);
        }

        private bool ReservationExists(int id)
        {
            return _context.Reservations.Any(e => e.Id == id);
        }
    }
}
