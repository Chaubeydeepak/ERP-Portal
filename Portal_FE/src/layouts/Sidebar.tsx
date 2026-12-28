import { NavLink } from 'react-router'
import { can } from '../features/auth/permissions.ts'
import { useAuth } from '../features/auth/useAuth.ts'

// A link with a permission is shown only to users who have it
const links = [
  { to: '/', label: 'Dashboard' },
  { to: '/tasks', label: 'Tasks', permission: 'Tasks.View' },
  { to: '/projects', label: 'Projects', permission: 'Projects.View' },
  { to: '/users', label: 'Users', permission: 'Users.View' },
  { to: '/change-password', label: 'Change password' },
]

const linkClass = ({ isActive }: { isActive: boolean }) =>
  `block rounded px-3 py-2 ${isActive ? 'bg-slate-700 text-white' : 'hover:bg-slate-800'}`

// Always visible on a wide screen; on a small screen it opens from the menu button
export function Sidebar({ open, onClose }: { open: boolean; onClose: () => void }) {
  const { state } = useAuth()
  if (state.status !== 'signedIn') return null

  const visible = links.filter((link) => !link.permission || can(state.user, link.permission))

  return (
    <>
      {open && (
        <button type="button" aria-label="Close menu" onClick={onClose} className="fixed inset-0 z-10 bg-black/40 md:hidden" />
      )}
      <aside
        className={`${open ? 'fixed inset-y-0 left-0 z-20' : 'hidden'} w-64 shrink-0 bg-slate-900 p-4 text-slate-300 md:static md:block`}
      >
        <p className="mb-6 flex items-center gap-2 text-xl font-semibold text-white">
          <img src="/favicon.svg" alt="" className="size-7" />
          WorkERP
        </p>
        <nav>
          {visible.map((link) => (
            <NavLink key={link.to} to={link.to} end className={linkClass} onClick={onClose}>
              {link.label}
            </NavLink>
          ))}
        </nav>
      </aside>
    </>
  )
}
