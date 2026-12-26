import { NavLink, Outlet } from 'react-router'

// The frame around every page: sidebar on the left, the page on the right
export function AppLayout() {
  return (
    <div className="flex min-h-screen bg-slate-50 text-slate-800">
      <aside className="w-52 shrink-0 bg-slate-900 p-4 text-slate-300">
        <p className="mb-6 flex items-center gap-2 text-xl font-semibold text-white">
          <img src="/favicon.svg" alt="" className="size-7" />
          WorkERP
        </p>
        <nav>
          <NavLink
            to="/"
            className={({ isActive }) => `block rounded px-3 py-2 ${isActive ? 'bg-slate-700 text-white' : ''}`}
          >
            Dashboard
          </NavLink>
        </nav>
      </aside>

      <main className="flex-1 p-8">
        {/* the current page appears here */}
        <Outlet />
      </main>
    </div>
  )
}
