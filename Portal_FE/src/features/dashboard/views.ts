import type { TaskSummary, TaskView } from '../tasks/types.ts'

// One entry for every tile: what it is called and which number it shows
export const views: { view: TaskView; label: string; count: keyof TaskSummary; empty: string }[] = [
  { view: 'all', label: 'Open tasks', count: 'open', empty: 'You have no open tasks.' },
  { view: 'overdue', label: 'Overdue', count: 'overdue', empty: 'Nothing is overdue.' },
  { view: 'today', label: 'Due today', count: 'today', empty: 'Nothing is due today.' },
  { view: 'upcoming', label: 'Next 7 days', count: 'upcoming', empty: 'Nothing is due in the next 7 days.' },
  { view: 'nodate', label: 'No due date', count: 'noDate', empty: 'Every open task has a due date.' },
]
