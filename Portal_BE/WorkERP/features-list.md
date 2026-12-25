# WorkERP Features List

Status: ✅ Done · 🔲 Planned

## Authentication ✅
- Login with email and password
- JWT access token (15 minutes) and refresh token (7 days, stored as a hash, replaced on every use)
- Logout
- Change password; a temporary password must be changed at first login
- Account lock for 15 minutes after 5 wrong passwords
- Rate limit of 10 requests per minute per IP on login, refresh and change password
- Every endpoint needs a login unless it is marked as public
- A user with a temporary password can only change the password and view their own details
- Errors are returned in one format, without internal details

## User management ✅
- No public registration: users are created by an Admin (or a role given `Users.Create`)
- List, view, create and update users; activate or deactivate
- Assign roles
- Reset a password
- Delete (soft delete)
- The last active Admin cannot be removed

## Roles and permissions ✅
- Roles: Admin, Manager, Employee
- Access is checked by permission
- Admin always has full access
- The permissions of Manager and Employee can be changed through the API

| Role | Default access |
|---|---|
| Admin | Everything |
| Manager | All task and meeting permissions, `Users.View` |
| Employee | `Tasks.View`, `Tasks.Create`, `Tasks.Update`, `Meetings.View` |

## Task management 🔲
- Create, update, delete and filter tasks
- Assign tasks, set priority, status and type

## Calendar and meetings 🔲
- Meetings with meeting links
- Calendar view

## Later 🔲
- Notifications
- Dashboard and reports
- Azure SQL Database deployment
- React frontend
