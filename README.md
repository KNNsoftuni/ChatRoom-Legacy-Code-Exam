# ChatRoom Legacy Code Exam

Solution for a Software Engineering exam on maintaining legacy code, based on
the supplied SoftUni exam skeleton. It targets .NET 10 and includes an async
service layer and InMemory-backed tests.

Read the [exam instructions](docs/05.Working-with-Legacy-Code-Exam.docx).

## Get your own working copy

1. Fork [this repository](https://github.com/Nik-Sun/ChatRoom-Legacy-Code-Exam)
   to your GitHub account.
2. Clone your fork to your computer and open `ChatRoom.sln`.
3. Keep your changes in your own repository and submit its GitHub URL.

## Student information

- Name: **Константин Николов**
- Class: **12 В.**

## Requirements and local database setup

- Install the **.NET 10 SDK**. All solution projects target `net10.0`.
- The web application uses SQL Server. On Windows, install SQL Server Express
  LocalDB; the default connection string in
  `ChatRoom.WebApp/appsettings.json` points to `(localdb)\mssqllocaldb` and the
  `ChatRoom` database.
- On first application startup, Entity Framework creates the database and
  applies the configured seed data. Ensure LocalDB is installed and available
  to your Windows account. To use another SQL Server instance, update
  `ConnectionStrings:DefaultConnection` in `appsettings.json` (or override it
  with ASP.NET Core configuration).
- Automated tests use a unique EF Core InMemory database per test. They do not
  connect to SQL Server.

## Build, test, and run

Run these commands from the solution root:

```text
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
dotnet run --project ChatRoom.WebApp
```

The launch profile serves the application at `https://localhost:13369` and
`http://localhost:13370`.

## Application overview

ChatRoom provides registration, login, chat rooms, room membership and messages.
Controllers delegate database operations to the asynchronous room, message and
membership services. Room owners can create, edit and delete rooms, and manage
room membership. The automated test suite uses EF Core InMemory databases.

Seeded demonstration accounts use the username as the password:

| Username | Password |
| --- | --- |
| guest | guest |
| guest2 | guest2 |
| maria | maria |

## Submission

Submit the URL of your GitHub repository and ensure the teacher has access. Do
not commit build outputs, IDE caches, database files or personal credentials.

## Source

Original teaching material: SoftUni / Software University, Software Engineering
course, Working with Legacy Code exam skeleton. The original ChatRoom project
is at <https://github.com/SoftUni/ChatRoom>. Existing third-party license files
are retained in `ChatRoom.WebApp/wwwroot/lib`.