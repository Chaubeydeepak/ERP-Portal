import { api } from '../../api/client.ts'
import type { Paged, Task, TaskSummary, TaskView } from './types.ts'

export async function getMySummary(): Promise<TaskSummary> {
  const { data } = await api.get<TaskSummary>('/work-items/my/summary')
  return data
}

export async function getMyTasks(view: TaskView, page: number): Promise<Paged<Task>> {
  const { data } = await api.get<Paged<Task>>('/work-items/my', { params: { view, page, pageSize: 10 } })
  return data
}
