using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservationMvc.Data;
using RestaurantReservationMvc.Models;

namespace RestaurantReservationMvc.Controllers;

[Authorize]
public class ReservationsController(ApplicationDbContext context, UserManager<IdentityUser> userManager) : Controller
{
    private const int TableCapacity = 5;

    public async Task<IActionResult> Index(string? status, string? search)
    {
        var query = context.Reservations
            .Include(reservation => reservation.User)
            .AsNoTracking()
            .AsQueryable();

        if (!User.IsInRole("Admin"))
        {
            var identityUser = await userManager.GetUserAsync(User);
            query = query.Where(reservation => reservation.User != null && reservation.User.IdentityUserId == identityUser!.Id);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(reservation => reservation.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(reservation =>
                reservation.FullName.Contains(search) || reservation.Email.Contains(search));
        }

        ViewBag.Status = status;
        ViewBag.Search = search;
        return View(await query.OrderBy(reservation => reservation.Date).ThenBy(reservation => reservation.Time).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var reservation = await context.Reservations
            .Include(item => item.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (reservation is null) return NotFound();
        if (!User.IsInRole("Admin") && reservation.User?.IdentityUserId != userManager.GetUserId(User)) return Forbid();
        return View(reservation);
    }

    public IActionResult Create()
    {
        return View(new Reservation { Date = DateTime.Today.AddDays(1) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FullName,Email,Phone,Date,Time,Guests,TableNumber,Seating,Occasion,SpecialRequests")] Reservation reservation)
    {
        ValidateDateAndTime(reservation);
        await ValidateCapacityAsync(reservation);

        if (!ModelState.IsValid)
        {
            return View(reservation);
        }

        var identityUserId = userManager.GetUserId(User);
        var customer = await context.Users.FirstOrDefaultAsync(user => user.IdentityUserId == identityUserId);
        if (customer is null)
        {
            ModelState.AddModelError(string.Empty, "No customer account is available. Seed the database before creating a reservation.");
            return View(reservation);
        }

        reservation.RefNumber = $"FE-{Guid.NewGuid():N}"[..10].ToUpperInvariant();
        reservation.Status = "Pending";
        reservation.Occasion ??= string.Empty;
        reservation.SpecialRequests ??= string.Empty;
        reservation.UserId = customer.Id;
        context.Add(reservation);
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Reservation created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var reservation = await context.Reservations.FindAsync(id);
        if (reservation is null) return NotFound();
        if (!await CanAccessReservationAsync(reservation)) return Forbid();
        return View(reservation);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Email,Phone,Date,Time,Guests,TableNumber,Seating,Occasion,SpecialRequests,Status")] Reservation input)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        ValidateDateAndTime(input);
        await ValidateCapacityAsync(input, id);
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var reservation = await context.Reservations.FindAsync(id);
        if (reservation is null)
        {
            return NotFound();
        }
        if (!await CanAccessReservationAsync(reservation)) return Forbid();

        reservation.FullName = input.FullName;
        reservation.Email = input.Email;
        reservation.Phone = input.Phone;
        reservation.Date = input.Date;
        reservation.Time = input.Time;
        reservation.Guests = input.Guests;
        reservation.Seating = input.Seating;
        reservation.Occasion = input.Occasion ?? string.Empty;
        reservation.SpecialRequests = input.SpecialRequests ?? string.Empty;

        if (User.IsInRole("Admin"))
        {
            reservation.TableNumber = input.TableNumber;
            reservation.Status = input.Status;
        }

        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Reservation updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var reservation = await context.Reservations
            .Include(item => item.User)
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        if (reservation is null) return NotFound();
        if (!User.IsInRole("Admin") && reservation.User?.IdentityUserId != userManager.GetUserId(User)) return Forbid();
        return View(reservation);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var reservation = await context.Reservations.FindAsync(id);
        if (reservation is null)
        {
            return NotFound();
        }
        if (!User.IsInRole("Admin") && reservation.UserId != (await context.Users.SingleAsync(user => user.IdentityUserId == userManager.GetUserId(User))).Id)
        {
            return Forbid();
        }

        context.Reservations.Remove(reservation);
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Reservation deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateCapacityAsync(Reservation reservation, int? excludedId = null)
    {
        var query = context.Reservations.Where(item => item.Date == reservation.Date && item.Time == reservation.Time);
        if (excludedId.HasValue)
        {
            query = query.Where(item => item.Id != excludedId.Value);
        }

        if (await query.CountAsync() >= TableCapacity)
        {
            ModelState.AddModelError(string.Empty, "No tables are available for this date and time.");
        }
    }

    private void ValidateDateAndTime(Reservation reservation)
    {
        var today = DateTime.Today;
        if (reservation.Date.Date < today)
        {
            ModelState.AddModelError(nameof(Reservation.Date), "Reservation date cannot be in the past.");
            return;
        }

        if (reservation.Date.Date == today && reservation.Time <= TimeOnly.FromDateTime(DateTime.Now))
        {
            ModelState.AddModelError(nameof(Reservation.Time), "Please choose a future reservation time.");
        }
    }

    private async Task<bool> CanAccessReservationAsync(Reservation reservation)
    {
        if (User.IsInRole("Admin")) return true;

        var identityUserId = userManager.GetUserId(User);
        return identityUserId is not null && await context.Users
            .AnyAsync(user => user.Id == reservation.UserId && user.IdentityUserId == identityUserId);
    }
}
