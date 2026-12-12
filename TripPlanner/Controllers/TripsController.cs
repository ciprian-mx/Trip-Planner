using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Controllers;

[Authorize(Roles = "Member,Admin")]
public class TripsController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public TripsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;
    }

    public IActionResult New()
    {
        return View(new Trip());
    }

    [HttpPost]
    public async Task<IActionResult> New(Trip trip)
    {
        trip.OrganizerId = _userManager.GetUserId(User);
        trip.CreatedAt = DateTime.Now;

        if (ModelState.IsValid)
        {
            trip.TripParticipants.Add(new TripParticipant
            {
                UserId = trip.OrganizerId!,
                JoinedAt = DateTime.Now
            });

            db.Trips.Add(trip);
            await db.SaveChangesAsync();

            TempData["message"] = "Călătoria a fost creată";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", new { id = trip.Id });
        }

        return View(trip);
    }
}