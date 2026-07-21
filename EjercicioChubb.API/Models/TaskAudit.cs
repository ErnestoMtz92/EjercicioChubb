using System.ComponentModel.DataAnnotations;

namespace EjercicioChubb.API.Models
{
    public class TaskAudit
    {
        [Key]
        public int AuditId { get; set; }

        public int TaskId { get; set; }

        public byte OldStatus { get; set; }

        public byte NewStatus { get; set; }

        public DateTime ChangedDate { get; set; }

        public string? ChangedBy { get; set; }

        public TaskItem? Task { get; set; }
    }
}
