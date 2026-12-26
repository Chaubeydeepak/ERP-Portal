import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { getMySummary, getMyTasks } from './api.ts'
import type { TaskView } from './types.ts'

// All task queries start with 'tasks', so one invalidate can refresh all of them later
export const useMySummary = () => useQuery({ queryKey: ['tasks', 'my-summary'], queryFn: getMySummary })

export const useMyTasks = (view: TaskView, page: number) =>
  useQuery({
    queryKey: ['tasks', 'my', view, page],
    queryFn: () => getMyTasks(view, page),
    placeholderData: keepPreviousData, // keep the old page on screen while the next one loads
  })
