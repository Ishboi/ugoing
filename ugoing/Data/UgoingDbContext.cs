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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<RideParticipant>()
                .HasKey(rp => new { rp.RideId, rp.UserId });
            modelBuilder.Entity<RideParticipant>()
                .HasOne(rp => rp.Ride)
                .WithMany()
                .HasForeignKey(rp => rp.RideId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RideParticipant>()
                .HasOne(rp => rp.User)
                .WithMany()
                .HasForeignKey(rp => rp.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ReputationVote>()
                .HasOne(rv => rv.FromUser)
                .WithMany(u => u.ReputationVotesGiven)
                .HasForeignKey(rv => rv.FromUserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ReputationVote>()
                .HasOne(rv => rv.ToUser)
                .WithMany(u => u.ReputationVotesReceived)
                .HasForeignKey(rv => rv.ToUserId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ReputationVote>()
                .HasIndex(rv => new { rv.FromUserId, rv.ToUserId, rv.Trait })
                .IsUnique();

            modelBuilder.Entity<ReputationVote>()
                .Property(rv => rv.Trait)
                .HasConversion<string>()
                .HasMaxLength(50);

            modelBuilder.Entity<Activity>()
                    .HasIndex(a => a.Name)
                    .IsUnique();

            modelBuilder.Entity<Activity>()
                .Property(a => a.Name)
                .UseCollation("SQL_Latin1_General_CP1_CI_AI");



        }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Ride> Rides { get; set; }
        public DbSet<ReputationVote> ReputationVotes { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<RideParticipant> RideParticipants { get; set; }
    }
}
