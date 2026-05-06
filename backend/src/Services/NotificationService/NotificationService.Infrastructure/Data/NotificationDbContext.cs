using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;

namespace NotificationService.Infrastructure.Data;

public class NotificationDbContext(DbContextOptions<NotificationDbContext> options) : DbContext(options)
{
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>(builder =>
        {
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Subject).IsRequired().HasMaxLength(255);
            builder.Property(n => n.Body).IsRequired().HasMaxLength(4000);
            builder.Property(n => n.Type).HasConversion<string>();
            builder.Property(n => n.Status).HasConversion<string>();
            builder.HasIndex(n => n.UserId);
            builder.Ignore(n => n.DomainEvents);
        });

        base.OnModelCreating(modelBuilder);
    }
}
