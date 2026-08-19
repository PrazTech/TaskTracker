using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Data;
using TaskTracker.Models;

namespace TaskTracker.Controllers;

public class TaskController : Controller
{
    private readonly ApplicationDbContext _database;

    public TaskController(ApplicationDbContext databaseConnection)
    {
        _database = databaseConnection;
    }

    public IActionResult Index()
    {
        // var allTasks = _database.Tasks.OrderByDescending(task => task.CreatedAt).ToList();
        // return View(allTasks);

        var allTasks = _database.Tasks.FromSqlRaw(@"SELECT ""Id"", ""Title"", ""Description"", ""Priority_Level"", ""IsCompleted"", ""CreatedAt"" FROM ""Tasks_Tracker"" ORDER BY ""CreatedAt"" DESC").ToList();
        return View(allTasks);
    }
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(TaskModel submittedData)
    {
        if (ModelState.IsValid)
        {
            // // Adds the new data to the EF'Core tracking system
            // _database.Tasks.Add(submittedData);

            // // Sends the command to the database to save it
            // _database.SaveChanges();

            _database.Database.ExecuteSqlInterpolated($@"
                INSERT INTO ""Tasks_Tracker"" (""Title"", ""Description"", ""Priority_Level"", ""IsCompleted"", ""CreatedAt"")
                VALUES ({submittedData.Title}, {submittedData.Description}, {submittedData.PriorityLevel}, {submittedData.IsCompleted}, {submittedData.CreatedAt})");

            return RedirectToAction("Index");
        }
        // If it failed, return the form with the inputs with errors
        return View(submittedData);
    }

    public IActionResult ToggleComplete(int id)
    {
        // Finding the task by the id in the database(PostgreSQL)
        // var task = _database.Tasks.Find(id);

        // // If the task is found
        // if (task != null)
        // {
        //     // Changes from true/false
        //     task.IsCompleted = !task.IsCompleted;

        //     _database.SaveChanges();
        // }
            _database.Database.ExecuteSqlInterpolated($@"
                UPDATE ""Tasks_Tracker""
                SET ""IsCompleted"" = NOT ""IsCompleted""
                WHERE ""Id"" = {id}");
        return RedirectToAction("Index");
    }
    public IActionResult Edit(int id)
    {
        var task = _database.Tasks.FromSqlInterpolated($"SELECT * FROM \"Tasks_Tracker\" WHERE \"Id\" = {id}").FirstOrDefault();

        if (task == null)
        {
            return View("NotFound");
        }
        return View(task);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(TaskModel updatedData)
    {
        if (ModelState.IsValid)
        {
            _database.Database.ExecuteSqlInterpolated($@"
                UPDATE ""Tasks_Tracker"" 
                SET ""Title"" = {updatedData.Title},
                    ""Description"" = {updatedData.Description},
                    ""Priority_Level"" = {updatedData.PriorityLevel},
                    ""IsCompleted"" = {updatedData.IsCompleted}
                    WHERE ""Id"" = {updatedData.Id}");

            return RedirectToAction("Index");
        }
        return View(updatedData);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        _database.Database.ExecuteSqlInterpolated($@"
            DELETE FROM ""Tasks_Tracker""
            WHERE ""Id"" = {id}");

        return RedirectToAction("Index");
    }
}