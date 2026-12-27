using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;
using TaskHub.Api.Domain.Entities;

namespace TaskHub.Api.Infrastructure.Persistence.Configurations
{
    public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.ToTable("tasks");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Description).HasColumnName("description");
            builder.Property(t=>t.Title).HasColumnName("title").HasMaxLength(30);
            builder.Property(t=>t.IsComplited).HasColumnName("id_completed").HasDefaultValue(false);
            builder.Property(t => t.Priority).HasColumnName("priority");
            builder.Property(t => t.CreatedAt).HasColumnName("created_at");
        }
    }
}
