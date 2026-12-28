import { useState } from 'react'
import { Outlet } from 'react-router'
import { Sidebar } from './Sidebar.tsx'
import { TopBar } from './TopBar.tsx'

// The frame around every page: sidebar on the left, top bar and page on the right
export function AppLayout() {
  const [menuOpen, setMenuOpen] = useState(false)

  return (
    <div className="flex min-h-screen bg-slate-50 text-slate-800">
      <Sidebar open={menuOpen} onClose={() => setMenuOpen(false)} />

      {/* min-w-0 lets a wide table scroll inside instead of stretching the page */}
      <div className="min-w-0 flex-1">
        <TopBar onMenu={() => setMenuOpen(true)} />
        <main className="p-4 md:p-8">
          {/* the current page appears here */}
          <Outlet />
        </main>
      </div>
    </div>
  )
}
