using Microsoft.EntityFrameworkCore;
using TaskHub.Api.Domain.Entities;
using TaskHub.Api.Infrastructure.Persistence.Configurations;

namespace TaskHub.Api.Infrastructure.Persistence
{
    public class ApplicationDbContext:DbContext
    {
        public DbSet<TaskItem> Tasks {  get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfiguration(new TaskItemConfiguration());
        }
    }
}
