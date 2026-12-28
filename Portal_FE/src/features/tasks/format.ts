import type { TaskPriority, TaskStatus } from './types.ts'

export const statusLabels: Record<TaskStatus, string> = {
  Todo: 'To do',
  InProgress: 'In progress',
  Done: 'Done',
  Blocked: 'Blocked',
  Cancelled: 'Cancelled',
}

export const priorityStyles: Record<TaskPriority, string> = {
  Low: 'bg-slate-100 text-slate-600',
  Medium: 'bg-sky-100 text-sky-800',
  High: 'bg-amber-100 text-amber-900',
  Critical: 'bg-red-100 text-red-800',
}

// "2026-12-31" is a date without a time. new Date(text) would read it as UTC
// and could show the previous day, so the parts are passed separately.
export function formatDate(value: string | null) {
  if (!value) return 'No date'

  const [year, month, day] = value.split('-').map(Number)
  return new Date(year, month - 1, day).toLocaleDateString('en-IN', { day: 'numeric', month: 'short', year: 'numeric' })
}
