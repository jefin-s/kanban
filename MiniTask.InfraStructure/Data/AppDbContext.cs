

using Microsoft.EntityFrameworkCore;
using MiniTask.Domain.Entities;

namespace MiniTask.InfraStructure.Data
{
    public  class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }
        public DbSet<Users> Users { get; set; }

        public DbSet<Project> Projects { get; set; }

        public DbSet<TaskItem> Tasks { get; set; }

        public DbSet<ProjectMember> ProjectMembers { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProjectMember>()
                .HasKey(x => new
                {
                    x.ProjectId,
                    x.UserId
                });
        }
    }
}
