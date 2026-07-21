using EjercicioChubb.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EjercicioChubb.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<User> Users { get; set; }

        public DbSet<TaskItem> Tasks { get; set; }

        public DbSet<TaskAudit> TaskAudits { get; set; }

        public DbSet<PendingTasksReport> PendingTasksReport { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskAudit>()
             .ToTable("TaskAudit")
             .HasKey(x => x.AuditId);
            modelBuilder.Entity<PendingTasksReport>()
                      .HasNoKey();
            modelBuilder.Entity<TaskItem>()
               .ToTable(tb => tb.HasTrigger("TR_Task_StatusAudit"));
        }
    }
}
