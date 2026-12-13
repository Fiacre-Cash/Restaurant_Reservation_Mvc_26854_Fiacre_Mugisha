using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RestaurantReservationMvc.Controllers;
using RestaurantReservationMvc.Data;
using RestaurantReservationMvc.Models;
using Xunit;

namespace RestaurantReservationMvc.Tests;

public class ReservationWorkflowTests
{
    [Fact]
    public void Reservation_RejectsGuestCountOutsideSupportedRange()
    {
        var reservation = new Reservation
        {
            FullName = "Test Guest",
            Email = "guest@example.com",
            Phone = "555-0100",
            Guests = 21,
            Seating = "Any"
        };
        var context = new ValidationContext(reservation);
        var results = new List<ValidationResult>();

        var valid = Validator.TryValidateObject(reservation, context, results, validateAllProperties: true);

        Assert.False(valid);
        Assert.Contains(results, result => result.MemberNames.Contains(nameof(Reservation.Guests)));
    }

    [Fact]
    public async Task AdminApprove_AssignsTableAndChangesStatus()
    {
        await using var context = CreateContext();
        var reservation = new Reservation { RefNumber = "FE-APPROVE", FullName = "Guest", Email = "guest@example.com", Phone = "555-0100", UserId = 1 };
        context.Reservations.Add(reservation);
        await context.SaveChangesAsync();
        var controller = new AdminController(context);
        controller.TempData = CreateTempData();

        var result = await controller.Approve(reservation.Id, 12);

        var updated = await context.Reservations.SingleAsync();
        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Approved", updated.Status);
        Assert.Equal(12, updated.TableNumber);
    }

    [Fact]
    public async Task AdminReject_ChangesStatus()
    {
        await using var context = CreateContext();
        var reservation = new Reservation { RefNumber = "FE-REJECT", FullName = "Guest", Email = "guest@example.com", Phone = "555-0100", UserId = 1 };
        context.Reservations.Add(reservation);
        await context.SaveChangesAsync();
        var controller = new AdminController(context);
        controller.TempData = CreateTempData();

        var result = await controller.Reject(reservation.Id);

        var updated = await context.Reservations.SingleAsync();
        Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Rejected", updated.Status);
    }

    [Fact]
    public async Task CustomerCannotViewAnotherCustomersReservation()
    {
        await using var context = CreateContext();
        context.Users.Add(new User { Id = 1, Name = "Owner", Email = "owner@example.com", IdentityUserId = "owner-id", Role = "Customer" });
        var reservation = new Reservation { RefNumber = "FE-PRIVATE", FullName = "Owner", Email = "owner@example.com", Phone = "555-0100", UserId = 1 };
        context.Reservations.Add(reservation);
        await context.SaveChangesAsync();

        var controller = new ReservationsController(context, CreateUserManager(context));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, "different-user-id")
                }, "Test"))
            }
        };

        var result = await controller.Details(reservation.Id);

        Assert.IsType<ForbidResult>(result);
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    private static UserManager<IdentityUser> CreateUserManager(ApplicationDbContext context)
    {
        return new UserManager<IdentityUser>(
            new UserStore<IdentityUser>(context),
            Options.Create(new IdentityOptions()),
            new PasswordHasher<IdentityUser>(),
            Array.Empty<IUserValidator<IdentityUser>>(),
            Array.Empty<IPasswordValidator<IdentityUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            NullLogger<UserManager<IdentityUser>>.Instance);
    }

    private static ITempDataDictionary CreateTempData()
    {
        return new TempDataDictionary(new DefaultHttpContext(), new EmptyTempDataProvider());
    }

    private sealed class EmptyTempDataProvider : ITempDataProvider
    {
        public IDictionary<string, object?> LoadTempData(HttpContext context) => new Dictionary<string, object?>();

        public void SaveTempData(HttpContext context, IDictionary<string, object?> values)
        {
        }
    }
}
