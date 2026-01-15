using Microsoft.EntityFrameworkCore;
using MoveUp.API.Models;

namespace MoveUp.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<CoachProfile> CoachProfiles { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<WorkoutPlan> WorkoutPlans { get; set; }
        public DbSet<MealPlan> MealPlans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration de User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Email).IsRequired();
                entity.Property(e => e.FirstName).IsRequired();
                entity.Property(e => e.LastName).IsRequired();
                entity.Property(e => e.Role).HasDefaultValue("User");
                entity.Property(e => e.IsApproved).HasDefaultValue(false);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("NOW()");

                // Relations
                entity.HasOne(u => u.Subscription)
                    .WithOne(s => s.User)
                    .HasForeignKey<Subscription>(s => s.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(u => u.CoachProfile)
                    .WithOne(cp => cp.User)
                    .HasForeignKey<CoachProfile>(cp => cp.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(u => u.Coach)
                    .WithMany()
                    .HasForeignKey(u => u.CoachId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configuration de CoachProfile
            modelBuilder.Entity<CoachProfile>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Specialization).HasMaxLength(100);
                entity.Property(e => e.HourlyRate).HasPrecision(10, 2);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("NOW()");

                entity.HasOne(cp => cp.User)
                    .WithOne(u => u.CoachProfile)
                    .HasForeignKey<CoachProfile>(cp => cp.UserId);
            });

            // Configuration de Subscription
            modelBuilder.Entity<Subscription>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PlanName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Price).HasPrecision(10, 2);
                entity.Property(e => e.StartDate).IsRequired();
                entity.Property(e => e.EndDate).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
            });

            // Configuration de WorkoutPlan
            modelBuilder.Entity<WorkoutPlan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Difficulty).HasMaxLength(50);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("NOW()");

                entity.HasOne(wp => wp.User)
                    .WithMany()
                    .HasForeignKey(wp => wp.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(wp => wp.Coach)
                    .WithMany()
                    .HasForeignKey(wp => wp.CoachId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuration de MealPlan
            modelBuilder.Entity<MealPlan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("NOW()");

                entity.HasOne(mp => mp.User)
                    .WithMany()
                    .HasForeignKey(mp => mp.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(mp => mp.Coach)
                    .WithMany()
                    .HasForeignKey(mp => mp.CoachId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}