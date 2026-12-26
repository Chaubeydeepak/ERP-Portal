import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { getUsers } from './api.ts'

export const useUsers = (page: number) =>
  useQuery({ queryKey: ['users', page], queryFn: () => getUsers(page), placeholderData: keepPreviousData })

// For every change: after success the user list is loaded again
export function useUserMutation<TInput, TResult>(change: (input: TInput) => Promise<TResult>) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: change,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['users'] }),
  })
}
