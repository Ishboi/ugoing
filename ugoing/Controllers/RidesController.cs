using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ugoing.Data;
using ugoing.ViewModels;
using ugoing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Tokens;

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

            var participants = await _dbContext.RideParticipants
                                               .Include(rp => rp.User)
                                               .AsNoTracking()
                                               .Where(rp => rp.RideId == id && rp.IsAttending == true)
                                               .ToListAsync();

            var user = await _userManager.GetUserAsync(User);
            var isAttending = false;

            
            if(user is not null)
            {
                isAttending = await _dbContext.RideParticipants
                                        .AsNoTracking()
                                        .AnyAsync(rp => rp.RideId == ride.Id && rp.UserId == user.Id && rp.IsAttending == true);
            }
            var rideDetails = new RideDetailsViewModel()
            {
                Participants = participants,
                IsAttending = isAttending,
                Ride = ride,
                IsCreator = user is not null && user?.Id == ride.CreatedByUserId,
                CompletedRideDate = ride.CompletedRideDate
            };

            return View(rideDetails);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(int rideId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if(currentUser is null)
            {
                return Challenge();
            }

            var ride = await _dbContext.Rides.FirstOrDefaultAsync(r => r.Id == rideId);

            if(ride is null)
            {
                return NotFound();
            }

            if(ride.CompletedRideDate is null)
            {
                var participation = await _dbContext.RideParticipants
                                                    .FirstOrDefaultAsync(p => p.RideId == rideId && p.UserId == currentUser.Id);

                if(participation is null)
                {
                    var newParticipation = new RideParticipant
                    {
                        RideId = rideId,
                        UserId = currentUser.Id,
                        IsAttending = true
                    };
                    _dbContext.RideParticipants.Add(newParticipation);
                }
                else
                {
                    participation.IsAttending = true;

                }
                await _dbContext.SaveChangesAsync();
                TempData["JOINED_RIDE"] = "You have joined this ride!";

            }


            return RedirectToAction("Details", new { id = ride.Id });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Leave(int rideId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if(currentUser is null)
            {
                return Challenge();
            }

            var ride = await _dbContext.Rides.FirstOrDefaultAsync(r => r.Id == rideId);

            if(ride is null)
            {
                return NotFound();
            }

            if(ride.CompletedRideDate is null)
            {
                var participation = await _dbContext.RideParticipants.FirstOrDefaultAsync(rp => rp.RideId == rideId && rp.UserId == currentUser.Id);

                if(participation is not null)
                {
                    participation.IsAttending = false;
                }
                else
                {
                    return NotFound();
                }
                await _dbContext.SaveChangesAsync();
                TempData["LEFT_RIDE"] = "You have left this ride.";

            }

            return RedirectToAction("Details", new { id = ride.Id });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmAttendance(int rideId, List<Guid> participantsUsersIds)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if(currentUser is null)
            {
                return Challenge();
            }

            var ride = await _dbContext.Rides
                                       .FirstOrDefaultAsync(r => r.Id == rideId);
            if(ride is null)
            {
                return NotFound();
            }

            if(ride.CreatedByUserId != currentUser.Id)
            {
                return Forbid();
            }
            if (ride.CompletedRideDate != null)
            {
                return Conflict();
            }
            var rideParticipants = await _dbContext.RideParticipants
                                                   .Where(rp => rp.RideId == rideId)
                                                   .ToListAsync();

            if(rideParticipants.Count == 0)
            {
                return NotFound();
            }

            foreach (var participant in rideParticipants)
            {
                participant.AttendanceConfirmed = participantsUsersIds
                                                   .Contains(participant.UserId) && participant.IsAttending == true;
            }

            await _dbContext.SaveChangesAsync();


            return RedirectToAction("Details", new { id = rideId});
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RideCompleted(int rideId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser is null)
            {
                return Challenge();
            }

            var ride = await _dbContext.Rides.FirstOrDefaultAsync(r => r.Id == rideId);

            if (ride is null)
            {
                return NotFound();
            }

            if (ride.CompletedRideDate != null) return Conflict();

            if (ride.CreatedByUserId != currentUser.Id)
            {
                return Forbid();
            }

            ride.CompletedRideDate = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();

            return RedirectToAction("Details", new { id = rideId });
        }
    }
}
