using Microsoft.EntityFrameworkCore;
using projManageApp.Core.Models;

namespace projManageApp.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Tables
        public DbSet<Client> Clients { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectTask> ProjectTasks { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<WebsiteMaintenance> WebsiteMaintenances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // CLIENT - PROJECT (1:N)
            modelBuilder.Entity<Project>()
                .HasOne(p => p.Client)
                .WithMany(c => c.Projects)
                .HasForeignKey(p => p.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            // PROJECT - TASK (1:N)
            modelBuilder.Entity<ProjectTask>()
                .HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            // PROJECT - PAYMENT (1:N)
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Project)
                .WithMany(pj => pj.Payments)
                .HasForeignKey(p => p.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
                

            // CLIENT - WEBSITE MAINTENANCE (1:N)
            modelBuilder.Entity<WebsiteMaintenance>()
                .HasOne(wm => wm.Client)
                .WithMany(c => c.WebsiteMaintenances)
                .HasForeignKey(wm => wm.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            // PROJECT (optional) - WEBSITE MAINTENANCE (1:N)
            modelBuilder.Entity<WebsiteMaintenance>()
                .HasOne(wm => wm.Project)
                .WithMany()
                .HasForeignKey(wm => wm.ProjectId)
                .OnDelete(DeleteBehavior.NoAction);

        }
    }
}
