using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.Models;

namespace TripPlanner.Services;

public class TripAccessService
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public TripAccessService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;
    }

    public async Task<bool> IsOrganizerAsync(int tripId, ClaimsPrincipal user)
    {
        var userId = _userManager.GetUserId(user);
        if (userId == null) return false;
        return await db.Trips.AnyAsync(t => t.Id == tripId && t.OrganizerId == userId);
    }

    public async Task<bool> IsParticipantAsync(int tripId, ClaimsPrincipal user)
    {
        var userId = _userManager.GetUserId(user);
        if (userId == null) return false;
        return await db.TripParticipants.AnyAsync(tp => tp.TripId == tripId && tp.UserId == userId);
    }

    public async Task<bool> CanManageAsync(int tripId, ClaimsPrincipal user)
    {
        return user.IsInRole("Admin") || await IsOrganizerAsync(tripId, user);
    }

    public async Task<bool> CanViewAsync(int tripId, ClaimsPrincipal user)
    {
        return user.IsInRole("Admin")
            || await IsOrganizerAsync(tripId, user)
            || await IsParticipantAsync(tripId, user);
    }
}