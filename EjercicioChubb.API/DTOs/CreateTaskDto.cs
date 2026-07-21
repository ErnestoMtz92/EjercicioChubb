namespace EjercicioChubb.API.DTOs
{
    public class CreateTaskDto
    {
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public byte Priority { get; set; }

        public DateTime DueDate { get; set; }

        public int UserId { get; set; }
    }
}
