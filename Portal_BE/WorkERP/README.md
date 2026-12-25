# WorkERP - Personal ERP & Work Management System

A modern, modular, and scalable **Personal ERP + Work Management System** built with Clean Architecture principles.

**Current Focus:** Backend development using ASP.NET Core 8

---

## 🎯 Project Goal

Yeh system mainly personal work management ke liye banaya ja raha hai jisme:

- Task Management
- Calendar & Meetings management
- Role-based multi-user support
- JWT Authentication
- Future mein React frontend

Database pehle Local SQL Server pe chalega, baad mein **Azure SQL Database (Free Tier)** pe deploy hoga.

---

## 🛠️ Tech Stack

| Layer          | Technology                          |
|----------------|-------------------------------------|
| Backend        | ASP.NET Core 8 Web API              |
| ORM            | Entity Framework Core 8             |
| Authentication | JWT Bearer Token + Refresh Token    |
| Database       | SQL Server → Azure SQL Database     |
| Frontend       | React (coming soon)                 |
| Architecture   | Clean Architecture (Modular)        |

---

## Solution Structure
- **WorkERP.API** → Controllers, Middleware, Entry point
- **WorkERP.Application** → Business Logic, Services, DTOs
- **WorkERP.Domain** → Entities, Enums
- **WorkERP.Infrastructure** → EF Core, Repositories, JWT, External services
- **WorkERP.Shared** → Common helpers & constants

## Features
- Task Management
- Calendar & Meetings
- Role Based Access Control (RBAC)
- JWT Authentication