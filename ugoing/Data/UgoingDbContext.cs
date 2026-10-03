using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ugoing.Models;

namespace ugoing.Data
{
    public class UgoingDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public UgoingDbContext(DbContextOptions<UgoingDbContext> options) : base(options)
        {
            

        }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Ride> Rides { get; set; }
        public DbSet<ReputationVote> ReputationVotes { get; set; }
    }
}
