using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ugoing.Data;
using ugoing.ViewModels;
using ugoing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ugoing.Controllers
{
    public class RidesController : Controller
    {
        private readonly UgoingDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        public RidesController(UgoingDbContext dbContext, UserManager<ApplicationUser> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }
        public async Task<IActionResult> Index()
        {
            var rides = await _dbContext.Rides.AsNoTracking().Include(r => r.Activities).ToListAsync();
            return View(rides);
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var activities = await _dbContext.Activities.AsNoTracking().ToListAsync();
            var model = new CreateRideViewModel
            {
                AvailableActivities = activities.Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = a.Name
                }).ToList()
            };
            return View(model);
        }   

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRideViewModel model)
        {
            if(model.SelectedActivityIds.Count == 0)
            {
                ModelState.AddModelError(nameof(model.SelectedActivityIds), "Please select at least one activity.");
            }
            var selectedIds = model.SelectedActivityIds.Distinct().ToList();
            var selectedActivities = await _dbContext.Activities
                                                     .Where(a => selectedIds.Contains(a.Id))
                                                     .ToListAsync();
            if(selectedIds.Count != selectedActivities.Count)
            {
                ModelState.AddModelError(nameof(model.SelectedActivityIds), "One or more selected activities are not valid.");
            }
            if(selectedActivities.Any(a => a.Name == "Anything" ) && selectedActivities.Count > 1)
            {
                ModelState.AddModelError(nameof(model.SelectedActivityIds), "Anything cannot be combined with other activities.");
            }
            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);    

                if(currentUser == null)
                {
                    return Challenge();
                }

                var ride = new Ride
                {
                    Country = model.Country,
                    Location = model.Location,
                    Difficulty = model.Difficulty,
                    CreatedByUserId = currentUser.Id,
                    Activities = selectedActivities
                };
                _dbContext.Rides.Add(ride);

                var rideParticipant = new RideParticipant
                {
                    IsAttending = true,
                    Ride = ride,
                    UserId = currentUser.Id
                };
                _dbContext.RideParticipants.Add(rideParticipant);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            model.AvailableActivities = await _dbContext.Activities.AsNoTracking()
                    .Select(a => new SelectListItem
                    {
                        Value = a.Id.ToString(),
                        Text = a.Name
                    }).ToListAsync();

            return View(model);
        }
        
        public async Task<IActionResult> Details(int id)
        {
            var ride = await _dbContext.Rides
                                       .AsNoTracking()
                                       .Include(r => r.Activities)
                                       .Include(r => r.CreatedByUser)
                                       .FirstOrDefaultAsync(r => r.Id == id);
            if(ride is null)
            {
                return NotFound();
            }
            return View(ride);
        }
    }
}
