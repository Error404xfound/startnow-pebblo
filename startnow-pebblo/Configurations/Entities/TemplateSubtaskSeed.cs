using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using startnow_pebblo.Domain;

namespace startnow_pebblo.Configurations.Entities;

public class TemplateSubtaskSeed : IEntityTypeConfiguration<TemplateSubtask>
{
    public void Configure(EntityTypeBuilder<TemplateSubtask> builder)
    {
        builder.HasData(
            new TemplateSubtask
            {
                Id = 1,
                Title = "Open your notes",
                Microcopy = "Just open them. That is the whole step.",
                OrderNo = 1,
                TemplateTaskId = 1,
                DateCreated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                DateUpdated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System",
                UpdatedBy = "System"
            },
            new TemplateSubtask
            {
                Id = 2,
                Title = "Read one page",
                Microcopy = "One page only.",
                OrderNo = 2,
                TemplateTaskId = 1,
                DateCreated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                DateUpdated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System",
                UpdatedBy = "System"
            },
            new TemplateSubtask
            {
                Id = 3,
                Title = "Pick a date and venue",
                Microcopy = "A rough idea is fine.",
                OrderNo = 1,
                TemplateTaskId = 2,
                DateCreated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                DateUpdated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System",
                UpdatedBy = "System"
            }
        );
    }
}