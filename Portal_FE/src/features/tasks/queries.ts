import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { useApiMutation } from '../../hooks/useApiMutation.ts'
import { getMySummary, getMyTasks, getTasks } from './api.ts'
import type { TaskFilters, TaskView } from './types.ts'

// All task queries start with 'tasks', so one invalidate refreshes the dashboard and the task list
export const useMySummary = () => useQuery({ queryKey: ['tasks', 'my-summary'], queryFn: getMySummary })

export const useMyTasks = (view: TaskView, page: number) =>
  useQuery({
    queryKey: ['tasks', 'my', view, page],
    queryFn: () => getMyTasks(view, page),
    placeholderData: keepPreviousData, // keep the old page on screen while the next one loads
  })

export const useTasks = (filters: TaskFilters, page: number) =>
  useQuery({
    queryKey: ['tasks', 'list', filters, page],
    queryFn: () => getTasks(filters, page),
    placeholderData: keepPreviousData,
  })

export const useTaskMutation = <TInput, TResult>(change: (input: TInput) => Promise<TResult>) =>
  useApiMutation(change, ['tasks'])
