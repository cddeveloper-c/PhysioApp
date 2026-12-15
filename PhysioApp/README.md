# Physio For Health

## Run now (sample data, no SQL Server)
Install the .NET 10 SDK, run `dotnet run` in this folder and open http://localhost:5000
Data lives in Data/SampleData.cs. Anything you add or edit is lost when the app stops.

## Switching to SQL Server later
Replace the two files in Controllers with the ones in Database/SqlServerControllers (remove the .txt ending), then follow the steps below.

## Structure
Controllers/VisitsController.cs  create, view, edit, delete, search
Models/  Patient, Visit          Data/AppDbContext.cs
Views/Visits/  Index, Form, Details (print)
Views/Shared/  _Layout, _Body (diagram)
wwwroot/  site.css, site.js      Database/setup.sql

## Setup
1. Install the .NET 10 SDK, SQL Server Express and SSMS.
2. Check the server name in appsettings.json (.\SQLEXPRESS by default; for LocalDB use (localdb)\\MSSQLLocalDB).
3. In the project folder:

       dotnet restore
       dotnet tool install --global dotnet-ef
       dotnet ef migrations add InitialCreate
       dotnet ef database update

4. In SSMS, run Database/setup.sql to add the sample data.
5. `dotnet run`, then open http://localhost:5000

Without migrations: run setup.sql alone, then `dotnet run`. Do not apply InitialCreate to a database whose tables were made by the script.

## Notes
- Put your logo at wwwroot/logo.png to show it on the printout.
- Bootstrap and validation scripts load from a CDN, so the PC needs internet.
- There is no login. The app listens on localhost only; keep it that way, and back up the database.

## Upgrading from the earlier version (adds Visits.FormType)
- Set up with migrations: `dotnet ef migrations add AddFormType` then `dotnet ef database update`.
- Set up with the SQL script only: run Database/setup.sql again.
