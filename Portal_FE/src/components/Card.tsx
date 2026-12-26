import type { ReactNode } from 'react'

type CardProps = {
  title: string
  children: ReactNode
}

// A white box with a title, used on many pages
export function Card({ title, children }: CardProps) {
  return (
    <section className="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
      <h2 className="mb-2 font-semibold">{title}</h2>
      {children}
    </section>
  )
}
