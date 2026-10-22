using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ugoing.Data;
using ugoing.ViewModels;
using ugoing.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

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
            var rides = await _dbContext.Rides.AsNoTracking().ToListAsync();
            return View(rides);
        }
        [Authorize]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRideViewModel model)
        {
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
                    CreatedByUserId = currentUser.Id
                };
                _dbContext.Rides.Add(ride);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(model);
        }
    }
}
