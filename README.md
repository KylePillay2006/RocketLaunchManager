# 🚀 RocketLaunchManager

A space-themed web app built with ASP.NET Core MVC for managing rockets, launchpads, and launches.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)
![EF Core](https://img.shields.io/badge/EF_Core-8.0-512BD4?style=flat-square&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
---

## What is this?

RocketLaunchManager lets you keep track of rockets, the pads they launch from, and the launches themselves. You can schedule launches, update their status, and search through them using filters — all through a clean dark-themed interface.

---

## What can it do?

- Add, edit, and delete **rockets** with specs like height, weight, and manufacturer
- Add, edit, and delete **launchpads** with a location, capacity, and an optional default rocket
- Schedule **launches** by picking a rocket, a pad, and a time
- **Search launches** by rocket, launchpad, status, or date range
- Track launch status: `Scheduled`, `Launched`, or `Cancelled`

---

## Built with

- **ASP.NET Core MVC** — handles routing, controllers, and views
- **Entity Framework Core** — talks to the database
- **SQL Server** — stores all the data
- **Razor Views** — renders the HTML pages
- **Custom CSS** — space-themed dark UI, no extra frontend frameworks needed

---

## How to run it

You'll need the [.NET 8 SDK](https://dotnet.microsoft.com/download) and SQL Server (LocalDB works fine) installed.
```bash
# 1. Clone the project
git clone https://github.com/your-username/RocketLaunchManager.git
cd RocketLaunchManager
```
```bash
# 2. Open appsettings.json and set your connection string
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=RocketLaunchDb;Trusted_Connection=True;"
}
```
```bash
# 3. Create the database
dotnet ef database update
```
```bash
# 4. Start the app
dotnet run
```

Then go to `https://localhost:5001` in your browser.

---

## Pages

| Page | URL |
|---|---|
| Rockets | `/Rockets` |
| Launchpads | `/Launchpads` |
| Launches | `/Launches` |
| Search Launches | `/Launches/Search` |

---

## 👤 Author
**Kyle Pillay**  
Final-year Application Development Student | Emeris  
📧 Email: kylepillay017@example.com  
🐙 GitHub: [https://github.com/KylePillay2006](https://github.com/KylePillay2006)  

© 2025 Kyle Pillay
