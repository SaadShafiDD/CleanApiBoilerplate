===============================
Project: Clean API Boilerplate
===============================

Description:
------------
This is a .NET Minimal API boilerplate using Clean Architecture. 
It includes:
- JWT Authentication (Register, Login, Change Password, Send OTP, Verify OTP)
- Serilog Logging
- MySQL / SQL Server DB (via EF Core, Code-First)
- Email via SendGrid or SMTP
- Layered structure: API / Application / Domain / Infrastructure
- Storage via Local, AzureBlob or S3
- CORS Handling
- Ready-to-use PowerShell script to rename boilerplate

Folder Structure:
-----------------
ProjName.API          -> Minimal API layer
ProjName.Application  -> Application layer (Services, Interfaces)
ProjName.Domain       -> Domain entities, models
ProjName.Infrastructure -> DB, Email, Logging implementations

Setup Instructions:
-------------------
1. Ensure .NET SDK 9.x installed
2. Navigate to project root in PowerShell
3. Run the rename script (only if starting from template):
   .\Rename-Boilerplate.ps1 -NewName ProjName

Restore & Build:
----------------
1. Restore packages:
   dotnet restore
2. Build the solution:
   dotnet build

Run Migrations:
---------------
dotnet ef migrations add InitialCreate --project ProjName.Infrastructure --startup-project ProjName.API
dotnet ef database update --project ProjName.Infrastructure --startup-project ProjName.API

Run API:
--------
1. Navigate to API project:
   dotnet run --project ProjName.API

2. Open browser or Postman:
   Health Check: http://localhost:5000/health
   Swagger UI (Dev only): http://localhost:5000/

Notes:
------
- Configure your database connection in appsettings.json (MySQL / SQL Server)
- Configure Auth:Jwt settings in appsettings.json
- Email provider (SMTP / SendGrid) can be set in appsettings.json
- Storage provider (Local / AzureBlob / S3) can be set in appsettings.json
- Swagger is only enabled in Development environment 