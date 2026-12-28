import { useSearchParams } from 'react-router'
import { taskPriorities, taskStatuses, type TaskFilters } from './types.ts'

// The filters and the page live in the URL, so reload, Back and a shared link keep them
export function useTaskFilters() {
  const [params, setParams] = useSearchParams()

  // anything unknown typed into the URL is ignored
  const oneOf = <T extends string>(list: readonly T[], value: string | null) => list.find((item) => item === value)
  const positive = (value: string | null) => (Number(value) > 0 ? Math.floor(Number(value)) : undefined)

  const filters: TaskFilters = {
    search: params.get('search') || undefined,
    status: oneOf(taskStatuses, params.get('status')),
    priority: oneOf(taskPriorities, params.get('priority')),
    projectNumber: positive(params.get('project')),
    assigneeNumber: positive(params.get('assignee')),
  }
  const page = positive(params.get('page')) ?? 1

  const setParam = (name: string, value: string) =>
    setParams(
      (current) => {
        const next = new URLSearchParams(current)
        if (value) next.set(name, value)
        else next.delete(name)
        if (name !== 'page') next.delete('page') // a new filter starts at page 1
        return next
      },
      { replace: name === 'search' }, // one history entry, not one per letter
    )

  return { filters, page, setParam }
}
