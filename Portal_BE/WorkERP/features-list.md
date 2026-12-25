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
| Manager | All task, meeting and project permissions, `Users.View` |
| Employee | `Tasks.View`, `Tasks.Create`, `Tasks.Update`, `Meetings.View`, `Projects.View` |

## History (audit) ✅
- Who created, last updated and deleted each user, project and task
- Full change history with old and new values, including role and permission changes
- Visible only with `Audit.View` (Admin by default)

## Projects and tasks ✅
- Projects to group tasks
- Create, view, update and delete tasks with title, description, status, priority, type and due date
- Short numbers for users, projects and tasks (`WERP-1`, project `101`)
- Lists are returned in pages
- One assignee per task
- Employees see only the tasks they created or were given

## Task improvements 🔲
- Filters, search, sorting and "My Tasks"
- Comments, activity history, subtasks, tags, attachments
- Kanban board, reminders, recurring tasks, time tracking

## Calendar and meetings 🔲
- Meetings with meeting links
- Calendar view

## Later 🔲
- Notifications
- Dashboard and reports
- Azure SQL Database deployment
- React frontend
