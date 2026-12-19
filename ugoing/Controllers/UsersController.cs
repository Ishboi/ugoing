using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ugoing.Data;
using ugoing.Models;
using ugoing.ViewModels;

namespace ugoing.Controllers
{
    public class UsersController : Controller
    {
        private readonly UgoingDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        public UsersController(UgoingDbContext dbContext, UserManager<ApplicationUser> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Profile(Guid userId)
        {
            var user = await _dbContext.Users
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(u => u.Id == userId);
            if(user is null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);

            var traits = await _dbContext.ReputationVotes
                                   .AsNoTracking()
                                   .Where(rv => rv.ToUserId == userId)
                                   .GroupBy(t => t.Trait)
                                   .Select(x => new ReputationTraitViewModel
                                   {
                                       Trait = x.Key,
                                       Count = x.Count()
                                   })
                                   .ToListAsync();
            var canVote = false;
            var traitsGiven = new List<ReputationTrait>();
            if(currentUser != null && currentUser.Id != userId)
            {
                var ridesTogether = await RidesWithCurrentUser(currentUser.Id);

                canVote = await HaveRodeTogether(userId, ridesTogether);

                traitsGiven = await _dbContext.ReputationVotes
                                           .AsNoTracking()
                                           .Where(rv => rv.FromUserId == currentUser.Id && rv.ToUserId == userId)
                                           .Select(rv => rv.Trait)
                                           .ToListAsync();
            }


            var profile = new UserProfileViewModel
            {
                Id = user.Id,
                DisplayName = user.DisplayName,
                Country = user.Country,
                ReputationTraits = traits,
                CanVote = canVote,
                TraitsGivenByCurrentUser = traitsGiven
            };

            return View(profile);

        }
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Vote(Guid toUserId, ReputationTrait trait)
        {
            if(!Enum.IsDefined(trait))
            {
                return BadRequest();
            }

            var currentUser = await _userManager.GetUserAsync(User);

            if (currentUser is null) return BadRequest();
            if(currentUser.Id == toUserId)
            {
                return BadRequest();
            }

            var userExists = await _dbContext.Users.AnyAsync(u => u.Id == toUserId);
            if (!userExists)
            {
                return NotFound();
            }

            var hasTraitBeenGiven = await _dbContext.ReputationVotes
                                              .AnyAsync(rp => rp.FromUserId == currentUser.Id && rp.ToUserId == toUserId && rp.Trait == trait);
            if (hasTraitBeenGiven)
            {
                return BadRequest();
            }

            var ridesWithUser = await RidesWithCurrentUser(currentUser.Id);

            var rodeTogetherOrNot = await HaveRodeTogether(toUserId, ridesWithUser);

            if (!rodeTogetherOrNot) return BadRequest();


            _dbContext.Add(new ReputationVote
            {
                FromUserId = currentUser.Id,
                ToUserId = toUserId,
                Trait = trait,
                CreatedAt = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync();

            return RedirectToAction("Profile", new { userId = toUserId });
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> WithdrawVote(Guid toUserId, ReputationTrait trait)
        {
            if (!Enum.IsDefined(trait))
            {
                return BadRequest();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser is null) return BadRequest();
            if (currentUser.Id == toUserId) return BadRequest();

            var userExists = await _dbContext.Users.AnyAsync(u => u.Id == toUserId);
            if (!userExists) return NotFound();

            var traitToRemove = await _dbContext.ReputationVotes
                                              .FirstOrDefaultAsync(rp => rp.FromUserId == currentUser.Id && rp.ToUserId == toUserId && rp.Trait == trait);
            if (traitToRemove is null)
            {
                return BadRequest();
            }

            _dbContext.Remove(traitToRemove);

            await _dbContext.SaveChangesAsync();

            return RedirectToAction("Profile", new { userId = toUserId });
        }

        private async Task<bool> HaveRodeTogether(Guid toUserId, List<int> ridesWithUser)
        {
            return await _dbContext.RideParticipants
                                       .Where(u => u.UserId == toUserId && u.IsAttending && u.AttendanceConfirmed)
                                       .AnyAsync(u => ridesWithUser.Contains(u.RideId));
        }

        private async Task<List<int>> RidesWithCurrentUser(Guid currentUserId)
        {

            return await _dbContext.RideParticipants
                                       .Where(u => u.UserId == currentUserId && u.IsAttending && u.AttendanceConfirmed && u.Ride.CompletedRideDate != null)
                                       .Select(u => u.RideId)
                                       .ToListAsync();
        }
    }
}
