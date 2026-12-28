# ERP-Portal (WorkERP)

Ek personal ERP + work management system: users, roles, projects aur tasks.

| Hissa | Folder | Tech |
|---|---|---|
| Backend | [Portal_BE/WorkERP](Portal_BE/WorkERP) | ASP.NET Core 8 Web API, EF Core, SQL Server |
| Frontend | [Portal_FE](Portal_FE) | React, TypeScript, Vite, Tailwind CSS |

## Chalane ka tareeka

Zarurat: .NET 8 SDK, SQL Server Express, Node.js 24.

**Pehli baar** (backend ke secrets aur database): [backend-guide.md](Portal_BE/WorkERP/backend-guide.md), section 6.

**Roz:**

```powershell
# terminal 1
cd Portal_BE/WorkERP
dotnet run --project WorkERP.API --launch-profile https

# terminal 2
cd Portal_FE
npm install      # pehli baar, ya package.json badalne par
npm run dev
```

App: http://localhost:5173 · Swagger: https://localhost:7071/swagger

## Screens

| Screen | Kaam | Kaun |
|---|---|---|
| Login | Sign in, temporary password badalna | sab |
| Dashboard | Mere tasks ki ginti aur list | `Tasks.View` |
| Tasks | Search, filter, banana, edit, assign, status | `Tasks.View` |
| Projects | Dekhna; banana, edit aur members | `Projects.View` / `Projects.Manage` |
| Users | User banana, role, password reset | `Users.View` + baaki permissions |

## Documents

| File | Kya milega |
|---|---|
| [Features list](Portal_BE/WorkERP/features-list.md) | Kya bana, kya baaki |
| [Architecture](Portal_BE/WorkERP/architecture.md) | Layers, folders, request ka rasta |
| [Coding rules](Portal_BE/WorkERP/coding-rules.md) | Code likhne ke niyam |
| [Backend guide](Portal_BE/WorkERP/backend-guide.md) | Backend kaise kaam karta hai |
| [Project guide (Hinglish)](Portal_BE/WorkERP/PROJECT-GUIDE-HINDI.md) | Beginners ke liye |
| [Backend learning module](Portal_BE/WorkERP/LEARNING-NOTES.md) | Concepts aur interview sawal |
| [Frontend learning notes](Portal_FE/LEARNING-NOTES.md) | React concepts aur interview sawal |
