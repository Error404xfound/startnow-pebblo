using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using startnow_pebblo.Domain;

namespace startnow_pebblo.Configurations.Entities;

public class TemplateTaskSeed : IEntityTypeConfiguration<TemplateTask>
{
    public void Configure(EntityTypeBuilder<TemplateTask> builder)
    {
        builder.HasData(
            new TemplateTask
            {
                Id = 1,
                Title = "Placeholder: revise one chapter",
                Details = "Placeholder template for testing.",
                Category = "Study",
                CoinValue = 10,
                EstimatedTime = 60,
                DateCreated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                DateUpdated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System",
                UpdatedBy = "System"
            },
            new TemplateTask
            {
                Id = 2,
                Title = "Placeholder: plan a CCA event",
                Details = "Placeholder template for testing.",
                Category = "CCA",
                CoinValue = 10,
                EstimatedTime = 90,
                DateCreated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                DateUpdated = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedBy = "System",
                UpdatedBy = "System"
            }
        );
    }
}