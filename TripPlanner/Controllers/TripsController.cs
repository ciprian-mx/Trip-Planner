using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TripPlanner.Data;
using TripPlanner.Models;
using TripPlanner.Services;
using Microsoft.EntityFrameworkCore;

namespace TripPlanner.Controllers;

[Authorize(Roles = "Member,Admin")]
public class TripsController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly TripAccessService _access;

    public TripsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, TripAccessService access)
    {
        db = context;
        _userManager = userManager;
        _access = access;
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

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        var trips = await db.Trips
            .Include(t => t.Organizer)
            .Include(t => t.TripParticipants)
            .Where(t => t.OrganizerId == userId
                     || t.TripParticipants.Any(tp => tp.UserId == userId))
            .OrderBy(t => t.StartDate)
            .ToListAsync();

        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
            ViewBag.Alert = TempData["messageType"];
        }

        return View(trips);
    }

    public async Task<IActionResult> Show(int id)
    {
        Trip? trip = await db.Trips
            .Include(t => t.Organizer)
            .Include(t => t.TripParticipants)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trip == null)
        {
            return NotFound();
        }

        // doar membrii călătoriei și Adminul au acces
        if (!await _access.CanViewAsync(id, User))
        {
            TempData["message"] = "Nu aveți acces la această călătorie";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }

        if (TempData.ContainsKey("message"))
        {
            ViewBag.Message = TempData["message"];
            ViewBag.Alert = TempData["messageType"];
        }

        ViewBag.CanManage = await _access.CanManageAsync(id, User);

        return View(trip);
    }

    public async Task<IActionResult> Edit(int id)
    {
        Trip? trip = await db.Trips.FindAsync(id);
        if (trip == null)
        {
            return NotFound();
        }

        if (!await _access.CanManageAsync(id, User))
        {
            TempData["message"] = "Nu aveți dreptul să modificați o călătorie care nu vă aparține";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }

        return View(trip);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, Trip requestTrip)
    {
        Trip? trip = await db.Trips.FindAsync(id);
        if (trip == null)
        {
            return NotFound();
        }

        if (!await _access.CanManageAsync(id, User))
        {
            TempData["message"] = "Nu aveți dreptul să modificați o călătorie care nu vă aparține";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }

        if (ModelState.IsValid)
        {
            trip.Title = requestTrip.Title;
            trip.Destination = requestTrip.Destination;
            trip.Description = requestTrip.Description;
            trip.StartDate = requestTrip.StartDate;
            trip.EndDate = requestTrip.EndDate;
            await db.SaveChangesAsync();

            TempData["message"] = "Călătoria a fost modificată";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", new { id = trip.Id });
        }

        return View(requestTrip);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        Trip? trip = await db.Trips.FindAsync(id);
        if (trip == null)
        {
            return NotFound();
        }

        if (!await _access.CanManageAsync(id, User))
        {
            TempData["message"] = "Nu aveți dreptul să ștergeți o călătorie care nu vă aparține";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Index");
        }

        db.Trips.Remove(trip);
        await db.SaveChangesAsync();

        TempData["message"] = "Călătoria " + trip.Title + " a fost ștearsă";
        TempData["messageType"] = "alert-success";
        return RedirectToAction("Index");
    }

}