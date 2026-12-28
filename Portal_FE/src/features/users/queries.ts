import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { useApiMutation } from '../../hooks/useApiMutation.ts'
import { getUserOptions, getUsers } from './api.ts'

export const useUsers = (page: number) =>
  useQuery({ queryKey: ['users', page], queryFn: () => getUsers(page), placeholderData: keepPreviousData })

export const useUserOptions = (enabled: boolean) =>
  useQuery({ queryKey: ['users', 'options'], queryFn: getUserOptions, enabled })

export const useUserMutation = <TInput, TResult>(change: (input: TInput) => Promise<TResult>) =>
  useApiMutation(change, ['users'])
