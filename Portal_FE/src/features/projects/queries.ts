import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { useApiMutation } from '../../hooks/useApiMutation.ts'
import { getMembers, getProjects } from './api.ts'

export const useProjects = (page: number) =>
  useQuery({ queryKey: ['projects', page], queryFn: () => getProjects(page, 10), placeholderData: keepPreviousData })

// For dropdowns: the first 100 projects, which is the most the API gives at once
export const useProjectOptions = (enabled = true) =>
  useQuery({ queryKey: ['projects', 'options'], queryFn: () => getProjects(1, 100), enabled, select: (page) => page.items })

// tasks show project names, so they are reloaded too
export const useProjectMutation = <TInput, TResult>(change: (input: TInput) => Promise<TResult>) =>
  useApiMutation(change, ['projects'], ['tasks'])

export const useProjectMembers = (number: number | null) =>
  useQuery({
    queryKey: ['projects', 'members', number],
    queryFn: () => getMembers(number!),
    enabled: number !== null,
  })
