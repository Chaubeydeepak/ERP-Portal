import type { Task, TaskChanges } from './types.ts'

// The current values of a task in the shape an update needs
export const toChanges = (task: Task): TaskChanges => ({
  title: task.title,
  description: task.description,
  status: task.status,
  priority: task.priority,
  type: task.type,
  dueDate: task.dueDate,
  projectNumber: task.projectNumber,
  assigneeNumber: task.assigneeNumber,
})
