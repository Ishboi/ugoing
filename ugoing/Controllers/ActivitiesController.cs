using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ugoing.Data;
using ugoing.Models;
using ugoing.ViewModels;

namespace ugoing.Controllers
{
    public class ActivitiesController : Controller
    {
        private readonly UgoingDbContext _dbContext;

        public ActivitiesController(UgoingDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateActivityViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var name = model.Name.Trim();
            if (string.IsNullOrWhiteSpace(name)){
                return BadRequest("Name can't be empty.");
            }
            var activity = await _dbContext.Activities.FirstOrDefaultAsync(a => a.Name == name);
            if (activity != null)
            {
                return Ok(new
                {
                    id = activity.Id,
                    name = activity.Name
                });
            }

            activity = new Activity
            {
                Name = name
            };
            _dbContext.Activities.Add(activity);

            try
            {
                await _dbContext.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlex && (sqlex.Number == 2601 || sqlex.Number == 2627))
            {

                return Conflict("Activity already exists.");
            }

            return Ok(new
            {
                id = activity.Id,
                name = activity.Name
            });
        }
    }
}
