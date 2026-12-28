# WorkERP Features List

Status: ✅ Done · 🔲 Planned

## Authentication ✅
- Login with email and password
- JWT access token (15 minutes) and refresh token (7 days, stored as a hash, replaced on every use)
- Logout
- Change password; a temporary password must be changed at first login
- Account lock for 15 minutes after 5 wrong passwords; the screen shows the attempts left and a countdown
- Rate limit per minute per IP: 10 for login and change password, 60 for refresh
- Refresh token kept in an HttpOnly, Secure, SameSite=Strict cookie
- Every endpoint needs a login unless it is marked as public
- A user with a temporary password can only change the password and view their own details
- Errors are returned in one format, without internal details

## User management ✅
- No public registration: users are created by an Admin (or a role given `Users.Create`)
- List, view, create and update users; activate or deactivate
- Assign one role to each user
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

## Email notifications ✅
- New account: login ID, temporary password and login URL
- Password reset and role change
- Sent in the background, with retries

## History (audit) ✅
- Who created, last updated and deleted each user, project and task
- Full change history with old and new values, including role and permission changes
- Visible only with `Audit.View` (Admin by default)

## Projects and tasks ✅
- Projects to group tasks
- Create, view, update and delete tasks with title, description, status, priority, type and due date
- Short numbers for users, projects and tasks (`WERP-1`, project `101`)
- Lists are returned in pages
- Search by title, description or task number
- Filter by status, priority, type, project, assignee and due date; sort the list
- My Tasks: today, overdue, upcoming, without date, and their counts
- One assignee per task
- Project members: managers and employees see only their own projects
- A manager sees all tasks of their projects; an employee only their own
- A manager can assign only to employees or themselves; a project task goes only to a member (or an Admin)

## Task improvements 🔲
- Search and filters for users and projects
- Comments, activity history, subtasks, tags, attachments
- Kanban board, reminders, recurring tasks, time tracking

## Calendar and meetings 🔲
- Meetings with meeting links
- Calendar view

## React frontend (in progress)
- ✅ Project setup, layout, wrapper API (`/gw`)
- ✅ Login, logout, change password, forced change of a temporary password
- ✅ Protected pages; the access token is renewed automatically
- ✅ Dashboard: my task counts and lists (open, overdue, today, next 7 days, no date) with paging
- ✅ Layout that also works on a phone
- ✅ Users screen: create, edit, role, reset password, activate/deactivate, delete
- ✅ Projects screen: create, edit, delete, view its tasks
- ✅ Tasks screen: search and filters, create, edit, assign, change status, delete
- 🔲 Role permissions and history screens

## Later 🔲
- In-app notifications
- Dashboard and reports
- Azure SQL Database deployment
