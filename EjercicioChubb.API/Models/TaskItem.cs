using System.ComponentModel.DataAnnotations;

namespace EjercicioChubb.API.Models
{
    public class TaskItem
    {
        [Key]
        public int TaskId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public byte Priority { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime DueDate { get; set; }

        public byte Status { get; set; }

        public int UserId { get; set; }

        public User? User { get; set; }
    }
}
