using System.ComponentModel.DataAnnotations;
namespace TaskTracker;
public record TaskItem
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
     public string Description { get; set; } = "";
     public DateTime DueDate { get; set; } = DateTime.Today;
     public bool Completed { get; set; } = false;
}
