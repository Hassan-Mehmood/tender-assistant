# Tender Assistant

Reads Arabic government tender PDFs and turns them into a checklist, with proof on the page.
The full plan is in [tender-assistant-plan.md](tender-assistant-plan.md).

**Status:** project and database are set up. No features yet.

## What you need

- .NET 10 SDK
- Node.js LTS
- Docker Desktop, running

## First-time setup

Run these from the project folder.

```powershell
.\scripts\setup-local.ps1
```

This creates a random database password, starts SQL Server and creates the tables. It is safe to run again.

```powershell
npm install --prefix web
```

## Start the app

Use two terminals, both in the project folder.

```powershell
dotnet run --project src/Tender.Api --launch-profile http
```

```powershell
npm run dev --prefix web
```

Then open <http://localhost:5173>. The page says whether the .NET app and the database are connected.

## Everyday commands

| What | Command |
|---|---|
| Start the database | `docker compose up -d` |
| Stop the database, keeping the data | `docker compose stop` |
| Run the tests (database must be running) | `dotnet test` |
| Add a database change | `dotnet ef migrations add <Name> --project src/Tender.Infrastructure --startup-project src/Tender.Api --output-dir Data/Migrations` |
| Apply database changes | `dotnet ef database update --project src/Tender.Infrastructure --startup-project src/Tender.Api` |

## What each folder is for

| Folder | Purpose |
|---|---|
| `src/Tender.Api` | The web app: receives requests from the browser |
| `src/Tender.Core` | The rules and main classes. Knows nothing about databases or the web |
| `src/Tender.Infrastructure` | Talks to the outside world: the database now, PDFs and AI later |
| `web` | The React screens |
| `tests` | Automatic checks |
| `scripts` | Setup helper |

## Database

SQL Server 2025 Developer edition, in Docker. It is free for development and testing, not for production.

| Table | Holds |
|---|---|
| `Tenders` | One row per uploaded tender |
| `TenderPages` | The text of each page, before and after the Arabic repair |

To look inside with SQL Server Management Studio or the VS Code SQL Server extension, connect to `127.0.0.1,1433` as user `sa`, and trust the server certificate. The password is in the `.env` file. Never share or commit that file.

## How this project was created

These are the commands that were run once. You don't need to run them again.

**.NET**

```powershell
dotnet new sln -n TenderAssistant
dotnet new gitignore

dotnet new webapi --use-controllers -n Tender.Api -o src/Tender.Api
dotnet new classlib -n Tender.Core -o src/Tender.Core
dotnet new classlib -n Tender.Infrastructure -o src/Tender.Infrastructure
dotnet new xunit -n Tender.Core.Tests -o tests/Tender.Core.Tests
dotnet new xunit -n Tender.Api.Tests -o tests/Tender.Api.Tests

dotnet sln add src/Tender.Api src/Tender.Core src/Tender.Infrastructure tests/Tender.Core.Tests tests/Tender.Api.Tests

dotnet add src/Tender.Infrastructure reference src/Tender.Core
dotnet add src/Tender.Api reference src/Tender.Core src/Tender.Infrastructure
dotnet add tests/Tender.Core.Tests reference src/Tender.Core
dotnet add tests/Tender.Api.Tests reference src/Tender.Api
```

**Database packages and first migration**

```powershell
dotnet add src/Tender.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
dotnet add src/Tender.Api package Microsoft.EntityFrameworkCore.Design --version 10.0.16
dotnet add src/Tender.Api package Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore --version 10.0.16
dotnet add tests/Tender.Api.Tests package Microsoft.AspNetCore.Mvc.Testing --version 10.0.16

dotnet new tool-manifest
dotnet tool install dotnet-ef --version 10.0.16
dotnet user-secrets init --project src/Tender.Api
dotnet ef migrations add InitialCreate --project src/Tender.Infrastructure --startup-project src/Tender.Api --output-dir Data/Migrations
```

**React**

```powershell
npm create vite@latest web -- --template react-ts
cd web
npm install
```

If a computer has no Node.js yet, install it first:

```powershell
winget install --id OpenJS.NodeJS.LTS --exact --source winget
```
