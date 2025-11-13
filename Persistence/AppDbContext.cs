using System;
using Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Persistence;

public class AppDbContext(DbContextOptions options) : IdentityDbContext<User>(options)
{
    public required DbSet<Activity> Activities { get; set; }

    public required DbSet<ActivityAttendee> ActivityAttendees { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ActivityAttendee>(x => x.HasKey(a => new { a.ActivityId, a.UserId }));

        // bellow we are configuring the relationships between ActivityAttendee, User, and Activity entities
        // it has one User and one Activity(HasOne)
        // with many Activities and Attendees(WithMany)
        // foreign keys are UserId and ActivityId respectively
        // add migration after this change > dotnet ef migrations add ActivityAttendeeAdded -p Persistence -s API
        // dotnet ef migrations add ActivityAttendeeAdded -p Persistence -s API with this command
        // we are specifying the project where the DbContext is located(-p -- Persistence) and the startup project(-s -- API)
        builder.Entity<ActivityAttendee>()
            .HasOne(x => x.User)
            .WithMany(x => x.Activities)
            .HasForeignKey(x => x.UserId);

        builder.Entity<ActivityAttendee>()
            .HasOne(x => x.Activity)
            .WithMany(x => x.Attendees)
            .HasForeignKey(x => x.ActivityId);
    }
}