export const taskStatuses = ['Todo', 'InProgress', 'Done', 'Blocked', 'Cancelled'] as const
export const taskPriorities = ['Low', 'Medium', 'High', 'Critical'] as const
export const taskTypes = ['General', 'Bug', 'Feature', 'Improvement', 'Research'] as const

export type TaskStatus = (typeof taskStatuses)[number]
export type TaskPriority = (typeof taskPriorities)[number]
export type TaskType = (typeof taskTypes)[number]

// The fields of the backend TaskResponse that the screens use
export type Task = {
  number: number
  code: string
  title: string
  description: string | null
  status: TaskStatus
  priority: TaskPriority
  type: TaskType
  dueDate: string | null // "2026-12-31"
  projectNumber: number | null
  projectName: string | null
  assigneeNumber: number | null
  assigneeName: string | null
}

export type NewTask = {
  title: string
  description: string | null
  priority: TaskPriority
  type: TaskType
  dueDate: string | null
  projectNumber: number | null
  assigneeNumber: number | null
}

// An update sends every field: an empty one clears the old value
export type TaskChanges = NewTask & { status: TaskStatus }

export type TaskFilters = {
  search?: string
  status?: TaskStatus
  priority?: TaskPriority
  projectNumber?: number
  assigneeNumber?: number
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
