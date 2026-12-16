using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Data;
using TripPlanner.Models;
using TripPlanner.Services;
using ActivityEntity = TripPlanner.Models.Activity;

namespace TripPlanner.Controllers;

[Authorize(Roles = "Member,Admin")]
public class ActivitiesController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly TripAccessService _access;
    private readonly IWebHostEnvironment _environment;

    public ActivitiesController(
        ApplicationDbContext context,
        TripAccessService access,
        IWebHostEnvironment environment)
    {
        db = context;
        _access = access;
        _environment = environment;
    }

    // GET: /Activities/Show/10
    [HttpGet]
    public async Task<IActionResult> Show(int id)
    {
        ActivityEntity? activity = await db.Activities
            .Include(a => a.Trip)
            .Include(a => a.AssignedUser)
            .Include(a => a.MediaItems)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity == null)
        {
            return NotFound();
        }

        if (!await _access.CanViewAsync(activity.TripId, User))
        {
            TempData["message"] = "Nu aveți dreptul să vizualizați această activitate";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        ViewBag.CanManage = await _access.CanManageAsync(activity.TripId, User);
        return View(activity);
    }

    // GET: /Activities/Create?tripId=5
    public async Task<IActionResult> Create(int tripId)
    {
        Trip? trip = await db.Trips.FindAsync(tripId);
        if (trip == null)
        {
            return NotFound();
        }

        if (!await _access.CanManageAsync(tripId, User))
        {
            TempData["message"] = "Nu aveți dreptul să adăugați activități la această călătorie";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = tripId });
        }

        var activity = new ActivityEntity
        {
            TripId = tripId,
            StartDate = trip.StartDate,
            EndDate = trip.EndDate,
            Status = ActivityStatus.ToDo
        };

        ViewBag.TripTitle = trip.Title;
        return View(activity);
    }

    // POST: /Activities/Create
    [HttpPost]
    public async Task<IActionResult> Create(ActivityEntity activity, IFormFile? imageFile, IFormFile? videoFile, string? videoUrl)
    {
        activity.Id = 0;

        Trip? trip = await db.Trips.FindAsync(activity.TripId);
        if (trip == null)
        {
            return NotFound();
        }

        if (!await _access.CanManageAsync(activity.TripId, User))
        {
            TempData["message"] = "Nu aveți dreptul să adăugați activități la această călătorie";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        ValidateFile(imageFile, [".jpg", ".jpeg", ".png", ".webp"], 5 * 1024 * 1024, "Imaginea trebuie să fie jpg, jpeg, png sau webp și max 5 MB.");
        ValidateFile(videoFile, [".mp4", ".webm"], 50 * 1024 * 1024, "Videoclipul trebuie să fie mp4 sau webm și max 50 MB.");

        string? embedUrl = null;
        if (!string.IsNullOrWhiteSpace(videoUrl) && !TryGetEmbedUrl(videoUrl, out embedUrl))
        {
            ModelState.AddModelError(string.Empty, "Linkul video este invalid. Folosește un link YouTube sau Vimeo.");
        }

        activity.UpdatedAt = DateTime.Now;

        if (ModelState.IsValid)
        {
            if (imageFile != null)
                activity.MediaItems.Add(new ActivityMedia { MediaType = ActivityMediaType.Image, UrlOrPath = await SaveFileAsync(imageFile) });

            if (videoFile != null)
                activity.MediaItems.Add(new ActivityMedia { MediaType = ActivityMediaType.UploadedVideo, UrlOrPath = await SaveFileAsync(videoFile) });

            if (embedUrl != null)
                activity.MediaItems.Add(new ActivityMedia { MediaType = ActivityMediaType.EmbedVideo, UrlOrPath = embedUrl });

            db.Activities.Add(activity);
            await db.SaveChangesAsync();

            TempData["message"] = "Activitatea a fost adăugată";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        ViewBag.TripTitle = trip.Title;
        ViewBag.VideoUrl = videoUrl;
        return View(activity);
    }

    // GET: /Activities/Edit/10
    public async Task<IActionResult> Edit(int id)
    {
        ActivityEntity? activity = await db.Activities
            .Include(a => a.Trip)
            .Include(a => a.MediaItems)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity == null)
        {
            return NotFound();
        }

        if (!await _access.CanManageAsync(activity.TripId, User))
        {
            TempData["message"] = "Nu aveți dreptul să modificați această activitate";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        ViewBag.TripTitle = activity.Trip?.Title;
        ViewBag.VideoUrl = activity.MediaItems.FirstOrDefault(m => m.MediaType == ActivityMediaType.EmbedVideo)?.UrlOrPath;
        return View(activity);
    }

    // POST: /Activities/Edit/10
    [HttpPost]
    public async Task<IActionResult> Edit(int id, ActivityEntity requestActivity, IFormFile? imageFile, IFormFile? videoFile, string? videoUrl)
    {
        if (id != requestActivity.Id)
        {
            return BadRequest();
        }

        ActivityEntity? activity = await db.Activities
            .Include(a => a.MediaItems)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity == null)
        {
            return NotFound();
        }

        if (!await _access.CanManageAsync(activity.TripId, User))
        {
            TempData["message"] = "Nu aveți dreptul să modificați această activitate";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        requestActivity.TripId = activity.TripId;
        ValidateFile(imageFile, [".jpg", ".jpeg", ".png", ".webp"], 5 * 1024 * 1024, "Imaginea trebuie să fie jpg, jpeg, png sau webp și max 5 MB.");
        ValidateFile(videoFile, [".mp4", ".webm"], 50 * 1024 * 1024, "Videoclipul trebuie să fie mp4 sau webm și max 50 MB.");

        string? embedUrl = null;
        bool hasVideoUrl = !string.IsNullOrWhiteSpace(videoUrl);
        if (hasVideoUrl && !TryGetEmbedUrl(videoUrl!, out embedUrl))
        {
            ModelState.AddModelError(string.Empty, "Linkul video este invalid. Folosește un link YouTube sau Vimeo.");
        }

        if (ModelState.IsValid)
        {
            activity.Title = requestActivity.Title;
            activity.Description = requestActivity.Description;
            activity.Status = requestActivity.Status;
            activity.StartDate = requestActivity.StartDate;
            activity.EndDate = requestActivity.EndDate;
            activity.UpdatedAt = DateTime.Now;

            if (imageFile != null)
            {
                var oldImages = activity.MediaItems.Where(m => m.MediaType == ActivityMediaType.Image).ToList();
                DeleteLocalMediaFiles(oldImages);
                foreach (var item in oldImages) activity.MediaItems.Remove(item);

                activity.MediaItems.Add(new ActivityMedia { MediaType = ActivityMediaType.Image, UrlOrPath = await SaveFileAsync(imageFile) });
            }

            if (videoFile != null || hasVideoUrl)
            {
                var oldVideos = activity.MediaItems
                    .Where(m => m.MediaType == ActivityMediaType.UploadedVideo || m.MediaType == ActivityMediaType.EmbedVideo)
                    .ToList();
                DeleteLocalMediaFiles(oldVideos);
                foreach (var item in oldVideos) activity.MediaItems.Remove(item);

                if (videoFile != null)
                    activity.MediaItems.Add(new ActivityMedia { MediaType = ActivityMediaType.UploadedVideo, UrlOrPath = await SaveFileAsync(videoFile) });
                else if (embedUrl != null)
                    activity.MediaItems.Add(new ActivityMedia { MediaType = ActivityMediaType.EmbedVideo, UrlOrPath = embedUrl });
            }

            await db.SaveChangesAsync();

            TempData["message"] = "Activitatea a fost actualizată";
            TempData["messageType"] = "alert-success";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        var trip = await db.Trips.FindAsync(activity.TripId);
        ViewBag.TripTitle = trip?.Title;
        ViewBag.VideoUrl = videoUrl;
        return View(requestActivity);
    }

    // POST: /Activities/Delete/10
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        ActivityEntity? activity = await db.Activities
            .Include(a => a.MediaItems)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity == null)
        {
            return NotFound();
        }

        if (!await _access.CanManageAsync(activity.TripId, User))
        {
            TempData["message"] = "Nu aveți dreptul să ștergeți această activitate";
            TempData["messageType"] = "alert-danger";
            return RedirectToAction("Show", "Trips", new { id = activity.TripId });
        }

        DeleteLocalMediaFiles(activity.MediaItems);

        int tripId = activity.TripId;
        db.Activities.Remove(activity);
        await db.SaveChangesAsync();

        TempData["message"] = "Activitatea a fost ștearsă";
        TempData["messageType"] = "alert-success";
        return RedirectToAction("Show", "Trips", new { id = tripId });
    }

    private void ValidateFile(IFormFile? file, string[] allowedExts, long maxBytes, string errorMessage)
    {
        if (file == null) return;
        string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (file.Length <= 0 || file.Length > maxBytes || !allowedExts.Contains(ext))
        {
            ModelState.AddModelError(string.Empty, errorMessage);
        }
    }

    private async Task<string> SaveFileAsync(IFormFile file)
    {
        string folder = Path.Combine(_environment.WebRootPath, "uploads", "activities");
        Directory.CreateDirectory(folder);
        string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
        await using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
        await file.CopyToAsync(stream);
        return $"/uploads/activities/{fileName}";
    }

    private void DeleteLocalMediaFiles(IEnumerable<ActivityMedia> mediaItems)
    {
        foreach (var media in mediaItems)
        {
            if (!string.IsNullOrWhiteSpace(media.UrlOrPath) && !media.UrlOrPath.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            {
                string filePath = Path.Combine(_environment.WebRootPath, media.UrlOrPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
        }
    }

    private static bool TryGetEmbedUrl(string url, out string? embedUrl)
    {
        embedUrl = null;
        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)) return false;
        string host = uri.Host.ToLowerInvariant();

        if (host.Contains("youtube.com"))
        {
            var v = uri.Query.TrimStart('?').Split('&')
                .Select(p => p.Split('='))
                .FirstOrDefault(p => p[0] == "v")?
                .ElementAtOrDefault(1);
            if (!string.IsNullOrWhiteSpace(v))
            {
                embedUrl = $"https://www.youtube.com/embed/{v}";
                return true;
            }
        }

        if (host == "youtu.be")
        {
            string id = uri.AbsolutePath.Trim('/');
            if (!string.IsNullOrWhiteSpace(id))
            {
                embedUrl = $"https://www.youtube.com/embed/{id}";
                return true;
            }
        }

        if (host.Contains("vimeo.com"))
        {
            string id = uri.AbsolutePath.Trim('/').Split('/').LastOrDefault() ?? "";
            if (id.Length > 0 && id.All(char.IsDigit))
            {
                embedUrl = $"https://player.vimeo.com/video/{id}";
                return true;
            }
        }

        return false;
    }
}

