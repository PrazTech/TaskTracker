using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskTracker.Models;

[Table("Tasks_Tracker")]
public class TaskModel
{
    [Key]
    public int Id { get; set; }
    [StringLength(50)]
    [Required]
    public string? Title { get; set; }
    [StringLength(100)]
    public string? Description { get; set; }
    [Column(name:"Priority_Level")]
    public int PriorityLevel { get; set; }
    public bool IsCompleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}