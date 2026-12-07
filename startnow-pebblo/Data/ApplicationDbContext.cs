using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using startnow_pebblo.Configurations.Entities;
using startnow_pebblo.Domain;
using startnow_pebblo.Configurations.Entities;

namespace startnow_pebblo.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<TemplateTask> TemplateTask { get; set; } = default!;
        public DbSet<TemplateSubtask> TemplateSubtask { get; set; } = default!;
        public DbSet<TaskList> TaskList { get; set; } = default!;
        public DbSet<TaskItem> TaskItem { get; set; } = default!;
        public DbSet<Subtask> Subtask { get; set; } = default!;
        public DbSet<UserNotification> UserNotification { get; set; } = default!;
        public DbSet<FocusSession> FocusSession { get; set; } = default!;
        public DbSet<CoinTransaction> CoinTransaction { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfiguration(new TemplateTaskSeed());
            builder.ApplyConfiguration(new TemplateSubtaskSeed());
        }
    }
}
