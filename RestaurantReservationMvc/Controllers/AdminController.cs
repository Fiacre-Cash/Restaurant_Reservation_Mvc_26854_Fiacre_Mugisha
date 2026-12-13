using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservationMvc.Data;

namespace RestaurantReservationMvc.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var reservations = await context.Reservations
            .Include(reservation => reservation.User)
            .AsNoTracking()
            .OrderBy(reservation => reservation.Status == "Pending" ? 0 : 1)
            .ThenBy(reservation => reservation.Date)
            .ThenBy(reservation => reservation.Time)
            .ToListAsync();
        ViewBag.TotalCount = reservations.Count;
        ViewBag.PendingCount = reservations.Count(reservation => reservation.Status == "Pending");
        ViewBag.ApprovedCount = reservations.Count(reservation => reservation.Status == "Approved");
        ViewBag.RejectedCount = reservations.Count(reservation => reservation.Status == "Rejected");
        ViewBag.CancelledCount = reservations.Count(reservation => reservation.Status == "Cancelled");
        return View(reservations);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, int tableNumber)
    {
        var reservation = await context.Reservations.FindAsync(id);
        if (reservation is null) return NotFound();
        if (tableNumber is < 1 or > 50)
        {
            TempData["ErrorMessage"] = "Table number must be between 1 and 50.";
            return RedirectToAction(nameof(Index));
        }

        reservation.Status = "Approved";
        reservation.TableNumber = tableNumber;
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Reservation {reservation.RefNumber} approved for table {tableNumber}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var reservation = await context.Reservations.FindAsync(id);
        if (reservation is null) return NotFound();
        reservation.Status = "Rejected";
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Reservation {reservation.RefNumber} rejected.";
        return RedirectToAction(nameof(Index));
    }
}
