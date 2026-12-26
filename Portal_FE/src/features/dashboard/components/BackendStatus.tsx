import { useQuery } from '@tanstack/react-query'
import { Card } from '../../../components/Card.tsx'
import { checkBackend } from '../api.ts'

export function BackendStatus() {
  const { isPending, isError } = useQuery({
    queryKey: ['backend-status'],
    queryFn: checkBackend,
    retry: false,
  })

  return (
    <Card title="Backend connection">
      {isPending && <p className="text-slate-500">Checking...</p>}
      {isError && <p className="text-red-600">Not connected. Start the API with the "https" profile.</p>}
      {!isPending && !isError && <p className="text-green-700">Connected</p>}
    </Card>
  )
}
