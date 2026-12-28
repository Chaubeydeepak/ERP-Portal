import { api } from '../../api/client.ts'
import type { NewTask, Paged, Task, TaskChanges, TaskFilters, TaskSummary, TaskView } from './types.ts'

export async function getMySummary(): Promise<TaskSummary> {
  const { data } = await api.get<TaskSummary>('/work-items/my/summary')
  return data
}

export async function getMyTasks(view: TaskView, page: number): Promise<Paged<Task>> {
  const { data } = await api.get<Paged<Task>>('/work-items/my', { params: { view, page, pageSize: 10 } })
  return data
}

export async function getTasks(filters: TaskFilters, page: number): Promise<Paged<Task>> {
  // Axios leaves out the filters that are undefined
  const { data } = await api.get<Paged<Task>>('/work-items', { params: { ...filters, page, pageSize: 10 } })
  return data
}

export async function createTask(task: NewTask): Promise<void> {
  await api.post('/work-items', task)
}

export async function updateTask(number: number, changes: TaskChanges): Promise<void> {
  await api.put(`/work-items/${number}`, changes)
}

export async function deleteTask(number: number): Promise<void> {
  await api.delete(`/work-items/${number}`)
}
