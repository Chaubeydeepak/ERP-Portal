import { BackendStatus } from '../components/BackendStatus.tsx'

export function DashboardPage() {
  return (
    <>
      <h1 className="mb-6 text-2xl font-semibold">Dashboard</h1>
      <div className="max-w-md">
        <BackendStatus />
      </div>
    </>
  )
}
