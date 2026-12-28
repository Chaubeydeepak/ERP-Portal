import { useMutation, useQueryClient, type QueryKey } from '@tanstack/react-query'

// For every change: after success the queries that show this data are loaded again
export function useApiMutation<TInput, TResult>(change: (input: TInput) => Promise<TResult>, ...staleKeys: QueryKey[]) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: change,
    onSuccess: () => Promise.all(staleKeys.map((queryKey) => queryClient.invalidateQueries({ queryKey }))),
  })
}
