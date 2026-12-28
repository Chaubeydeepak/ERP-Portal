import type { ReactNode } from 'react'

// A centred card for the pages without a sidebar
export function AuthLayout({ title, children }: { title: string; children: ReactNode }) {
  return (
    <div className="flex min-h-screen items-center justify-center bg-slate-100 p-4 text-slate-800">
      <div className="w-full max-w-sm rounded-xl bg-white p-8 shadow">
        <p className="mb-6 flex items-center justify-center gap-2 text-2xl font-semibold">
          <img src="/favicon.svg" alt="" className="size-8" />
          WorkERP
        </p>
        <h1 className="mb-4 text-lg font-semibold">{title}</h1>
        {children}
      </div>
    </div>
  )
}
