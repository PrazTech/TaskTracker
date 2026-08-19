using Microsoft.EntityFrameworkCore;
using TaskTracker.Models;

namespace TaskTracker.Data;

// INHERITS DbContext becomes ": DbContext"
public class ApplicationDbContext : DbContext
{
    // The CONSTRUCTOR that accepts and passes settings
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // The PROPERTY Tasks AS DatabaseSet
    public DbSet<TaskModel> Tasks { get; set; }
}