# 📋 Task Tracker (ASP.NET Core MVC & EF Core)

A full-stack task management web application built with **C#**, **ASP.NET Core MVC**, and **Entity Framework Core**. This application enables users to efficiently manage, organize, and track tasks with full database persistence.

---

## ✨ Features

- **Full CRUD Operations:** Create, read, update, and delete tasks seamlessly.
- **Task Management:** Track task status (Pending, In Progress, Completed), set due dates, and organize priority levels.
- **Database Persistence:** Integrated with Entity Framework Core for smooth data mapping and persistence.
- **Responsive Layout:** Clean user interface designed for both desktop and mobile views.

---

## 🛠️ Tech Stack

- **Backend:** C#, ASP.NET Core MVC (.NET 10)
- **ORM / Data Access:** Entity Framework Core
- **Database:** PostgreSQL
- **Frontend:** HTML5, CSS3, Razor Views, Bootstrap

---

## 🚀 Getting Started

Follow these instructions to get a local copy of the project up and running on your machine.

### Prerequisites

Ensure you have the following installed:

- [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or later recommended)
- Database Server (e.g., [PostgreSQL](https://www.postgresql.org/) or [SQL Server](https://www.microsoft.com/sql-server))
- An IDE such as [Visual Studio Code](https://code.visualstudio.com/)

---

### 📦 Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/PrazTech/TaskTracker.git
   cd TaskTracker
   ```
2. **Configure Database Connection**
- Open appsettings.json and update the connection string to match your database credentials:
  ```
  "ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=TaskTrackerDb;Username=your_username;Password=your_password"
  }
  ```
3. **Apply Database Migrations**
- Run the following command in your terminal to apply the EF Core migrations and set up the database schema:
```
dotnet ef database update
```
4. **Run the Application**
```
dotnet run
```
5. **Access the App**
- Open your browser and navigate to https://localhost:7xxx or http://localhost:5xxx (as displayed in your terminal output).