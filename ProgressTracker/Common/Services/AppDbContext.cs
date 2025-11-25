using Common.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Common.Services
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer(@"Server=localhost\SQLEXPRESS;Database=TaskTrackerDb;User Id=sa;Password=fmi;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // USERS
            modelBuilder.Entity<User>()
                .HasKey(i => i.Id);

            modelBuilder.Entity<User>()
                .HasData(new User()
            {
                Id = 1,
                Username = "admin",
                Password = "adminpass",
                FirstName = "Admini",
                LastName = "Strator"
            });

            // PROJECTS
            modelBuilder.Entity<Project>()
                .HasKey(i => i.Id);

            modelBuilder.Entity<Project>()
                .HasOne(i => i.Owner)
                .WithMany()
                .HasForeignKey(i => i.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // PROJECTMEMBER
            modelBuilder.Entity<ProjectMember>()
                .HasKey(i => i.Id);

            modelBuilder.Entity<ProjectMember>()
                .HasOne(i => i.User)
                .WithMany()
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProjectMember>()
                .HasOne(i => i.Project)
                .WithMany()
                .HasForeignKey(i => i.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
