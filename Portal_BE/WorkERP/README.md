# WorkERP - Personal ERP & Work Management System

A modern, modular, and scalable **Personal ERP + Work Management System** built with Clean Architecture principles.

**Abhi:** Backend (ASP.NET Core 8) aur React frontend dono chal rahe hain: login, dashboard, tasks, projects aur users.

---

## 🎯 Project Goal

Yeh system mainly personal work management ke liye banaya ja raha hai jisme:

- ✅ Task Management with projects
- Calendar & Meetings management
- Role-based multi-user support
- ✅ JWT Authentication with refresh tokens
- ✅ React frontend

Database pehle Local SQL Server pe chalega, baad mein **Azure SQL Database (Free Tier)** pe deploy hoga.

---

## 🛠️ Tech Stack

| Layer          | Technology                          |
|----------------|-------------------------------------|
| Backend        | ASP.NET Core 8 Web API              |
| ORM            | Entity Framework Core 8             |
| Authentication | JWT Bearer Token + Refresh Token    |
| Database       | SQL Server → Azure SQL Database     |
| Frontend       | React + TypeScript + Vite           |
| Architecture   | Clean Architecture (Modular)        |

---

## Solution Structure
- **WorkERP.API** → Controllers, Middleware, Entry point
- **WorkERP.Application** → Business Logic, Services, DTOs
- **WorkERP.Domain** → Entities, Enums
- **WorkERP.Infrastructure** → EF Core, JWT, password hashing, seed data
- **WorkERP.Shared** → Common helpers & constants

## Features
- ✅ Task Management with projects
- Calendar & Meetings
- ✅ Role Based Access Control (RBAC) and user management
- ✅ JWT Authentication with refresh tokens
- ✅ Web app: dashboard, tasks, projects, users (see [../../Portal_FE](../../Portal_FE))

## Documents
- [Project guide (Hindi + English)](PROJECT-GUIDE-HINDI.md): the project explained for beginners
- [Backend learning module](LEARNING-NOTES.md): every concept used, why, and interview answers
- [Backend guide](backend-guide.md): how everything works, and how to run it on a new computer
- [Features list](features-list.md)
- [Coding rules](coding-rules.md)
- [Architecture](architecture.md)
