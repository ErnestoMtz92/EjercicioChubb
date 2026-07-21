namespace EjercicioChubb.API.Models
{
    public class PendingTasksReport
    {
        public int UserId { get; set; }
        public string User { get; set; } = string.Empty;
        public int TotalPending { get; set; }
        public int TotalOverdue { get; set; }
    }
}
