using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ugoing.Data;

namespace ugoing.Controllers
{
    public class RidesController : Controller
    {
        private readonly UgoingDbContext _dbContext;
        public RidesController(UgoingDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IActionResult> Index()
        {
            var rides = await _dbContext.Rides.AsNoTracking().ToListAsync();
            return View(rides);
        }
    }
}
