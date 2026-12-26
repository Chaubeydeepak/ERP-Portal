export type TaskStatus = 'Todo' | 'InProgress' | 'Done' | 'Blocked' | 'Cancelled'
export type TaskPriority = 'Low' | 'Medium' | 'High' | 'Critical'

// The fields of the backend TaskResponse that the screens use
export type Task = {
  number: number
  code: string
  title: string
  status: TaskStatus
  priority: TaskPriority
  dueDate: string | null // "2026-12-31"
  projectName: string | null
}

export type TaskView = 'all' | 'overdue' | 'today' | 'upcoming' | 'nodate'

export type TaskSummary = {
  open: number
  today: number
  overdue: number
  upcoming: number
  noDate: number
}

export type Paged<T> = {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
}
