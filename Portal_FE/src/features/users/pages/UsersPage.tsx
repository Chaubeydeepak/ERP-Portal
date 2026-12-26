import { useState } from 'react'
import { Button } from '../../../components/Button.tsx'
import { Card } from '../../../components/Card.tsx'
import { Drawer } from '../../../components/Drawer.tsx'
import { ErrorMessage } from '../../../components/ErrorMessage.tsx'
import { Pagination } from '../../../components/Pagination.tsx'
import { can } from '../../auth/permissions.ts'
import { useAuth } from '../../auth/useAuth.ts'
import { CreateUserForm } from '../components/CreateUserForm.tsx'
import { ManageUser } from '../components/ManageUser.tsx'
import { UsersTable } from '../components/UsersTable.tsx'
import { useUsers } from '../queries.ts'

// which panel is open: none, the create form, or one user
type Panel = null | 'create' | number

function UsersList() {
  const { state } = useAuth()
  const [page, setPage] = useState(1)
  const [panel, setPanel] = useState<Panel>(null)
  const { data, error, isPending, refetch } = useUsers(page)
  if (state.status !== 'signedIn') return null

  const me = state.user
  const mayChange = ['Users.Update', 'Users.Delete', 'Roles.Manage'].some((permission) => can(me, permission))
  // taken from the list, so the panel always shows the newest data
  const selected = data?.items.find((user) => user.number === panel)
  const close = () => setPanel(null)

  return (
    <>
      <div className="mb-6 flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-2xl font-semibold">Users</h1>
        {can(me, 'Users.Create') && <Button onClick={() => setPanel('create')}>+ New user</Button>}
      </div>

      <Card title={data ? `All users (${data.totalCount})` : 'All users'}>
        {isPending && <p className="text-sm text-slate-500">Loading...</p>}
        {error && <ErrorMessage error={error} onRetry={refetch} />}
        {data && (
          <>
            <UsersTable
              users={data.items}
              // only an Admin can manage an Admin
              canManage={(user) => mayChange && (me.roles.includes('Admin') || !user.roles.includes('Admin'))}
              onManage={(user) => setPanel(user.number)}
            />
            <Pagination page={data.page} pageSize={data.pageSize} totalCount={data.totalCount} onChange={setPage} />
          </>
        )}
      </Card>

      {panel === 'create' && (
        <Drawer title="New user" onClose={close}>
          <CreateUserForm onDone={close} />
        </Drawer>
      )}
      {selected && (
        <Drawer title={selected.fullName} onClose={close}>
          <ManageUser key={selected.number} user={selected} onDeleted={close} />
        </Drawer>
      )}
    </>
  )
}

export function UsersPage() {
  const { state } = useAuth()
  if (state.status !== 'signedIn') return null

  return can(state.user, 'Users.View') ? <UsersList /> : <p className="text-slate-600">You do not have access to users.</p>
}
