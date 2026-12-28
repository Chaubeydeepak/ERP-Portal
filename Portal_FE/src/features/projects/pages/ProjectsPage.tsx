import { useState } from 'react'
import { Button } from '../../../components/Button.tsx'
import { Card } from '../../../components/Card.tsx'
import { Drawer } from '../../../components/Drawer.tsx'
import { ErrorMessage } from '../../../components/ErrorMessage.tsx'
import { Pagination } from '../../../components/Pagination.tsx'
import { can } from '../../auth/permissions.ts'
import { useAuth } from '../../auth/useAuth.ts'
import { DeleteProject } from '../components/DeleteProject.tsx'
import { MembersForm } from '../components/MembersForm.tsx'
import { ProjectForm } from '../components/ProjectForm.tsx'
import { ProjectsTable } from '../components/ProjectsTable.tsx'
import { useProjects } from '../queries.ts'
import type { Project } from '../types.ts'

function ProjectsList({ canManage, isAdmin }: { canManage: boolean; isAdmin: boolean }) {
  const [page, setPage] = useState(1)
  // null: no panel, 'create': new project, otherwise the project being edited
  const [panel, setPanel] = useState<null | 'create' | Project>(null)
  const { data, error, isPending, refetch } = useProjects(page)
  const close = () => setPanel(null)

  return (
    <>
      <div className="mb-6 flex flex-wrap items-center justify-between gap-3">
        <h1 className="text-2xl font-semibold">Projects</h1>
        {canManage && <Button onClick={() => setPanel('create')}>+ New project</Button>}
      </div>

      <Card title={data ? `All projects (${data.totalCount})` : 'All projects'}>
        {isPending && <p className="text-sm text-slate-500">Loading...</p>}
        {error && <ErrorMessage error={error} onRetry={refetch} />}
        {data && data.items.length === 0 && <p className="text-sm text-slate-500">{isAdmin ? 'No projects yet.' : 'You are not a member of any project yet.'}</p>}
        {data && data.items.length > 0 && (
          <>
            <ProjectsTable projects={data.items} onEdit={canManage ? setPanel : undefined} />
            <Pagination page={data.page} pageSize={data.pageSize} totalCount={data.totalCount} onChange={setPage} />
          </>
        )}
      </Card>

      {panel === 'create' && (
        <Drawer title="New project" onClose={close}>
          <ProjectForm onDone={close} />
        </Drawer>
      )}
      {panel !== null && panel !== 'create' && (
        <Drawer title={panel.name} onClose={close}>
          <ProjectForm key={panel.number} project={panel} onDone={close} />
          <section className="mt-6 border-t border-slate-200 pt-4">
            <h3 className="mb-3 font-semibold">Members</h3>
            <MembersForm key={panel.number} project={panel.number} isAdmin={isAdmin} />
          </section>
          {isAdmin && (
            <div className="mt-6 border-t border-slate-200 pt-4">
              <DeleteProject project={panel} onDeleted={close} />
            </div>
          )}
        </Drawer>
      )}
    </>
  )
}

export function ProjectsPage() {
  const { state } = useAuth()
  if (state.status !== 'signedIn') return null

  return can(state.user, 'Projects.View') ? (
    <ProjectsList canManage={can(state.user, 'Projects.Manage')} isAdmin={state.user.roles.includes('Admin')} />
  ) : (
    <p className="text-slate-600">You do not have access to projects.</p>
  )
}
