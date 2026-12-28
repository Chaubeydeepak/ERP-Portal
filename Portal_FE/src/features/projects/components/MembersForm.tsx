import { useState } from 'react'
import { Button } from '../../../components/Button.tsx'
import { ErrorMessage } from '../../../components/ErrorMessage.tsx'
import { FormError } from '../../../components/FormError.tsx'
import { useUserOptions } from '../../users/queries.ts'
import { setMembers } from '../api.ts'
import { useProjectMembers, useProjectMutation } from '../queries.ts'
import type { Member } from '../types.ts'

type Person = { number: number; fullName: string; role: string }

// Starts with the saved members, so it is shown only after they are loaded
function MemberList({ project, members, people, isAdmin }: { project: number; members: Member[]; people: Person[]; isAdmin: boolean }) {
  // an Admin sees every project, so is not listed; others add and remove only employees
  const choices = people.filter((p) => p.role !== 'Admin' && (isAdmin || p.role === 'Employee'))
  const others = members.filter((m) => !choices.some((c) => c.number === m.number))
  const [chosen, setChosen] = useState(() => new Set(members.map((m) => m.number)))
  const save = useProjectMutation((numbers: number[]) => setMembers(project, numbers))

  const toggle = (number: number) =>
    setChosen((current) => {
      const next = new Set(current)
      if (!next.delete(number)) next.add(number)
      return next
    })

  return (
    <>
      {others.length > 0 && (
        <p className="mb-2 text-sm text-slate-500">Also in this project: {others.map((m) => m.fullName).join(', ')}</p>
      )}
      {choices.length === 0 && <p className="mb-3 text-sm text-slate-500">There is nobody to add yet.</p>}
      <div className="mb-3 max-h-60 overflow-y-auto">
        {choices.map((person) => (
          <label key={person.number} className="flex items-center gap-2 py-1">
            <input type="checkbox" checked={chosen.has(person.number)} onChange={() => toggle(person.number)} />
            {person.fullName} <span className="text-sm text-slate-500">({person.role})</span>
          </label>
        ))}
      </div>
      <FormError error={save.error} />
      <div className="flex items-center gap-3">
        <Button disabled={save.isPending} onClick={() => save.mutate([...chosen])}>
          Save members
        </Button>
        {save.isSuccess && <span className="text-sm text-green-700">Saved ✓</span>}
      </div>
    </>
  )
}

export function MembersForm({ project, isAdmin }: { project: number; isAdmin: boolean }) {
  const members = useProjectMembers(project)
  const people = useUserOptions(true)
  const error = members.error ?? people.error

  if (error) return <ErrorMessage error={error} onRetry={() => Promise.all([members.refetch(), people.refetch()])} />
  if (!members.data || !people.data) return <p className="text-sm text-slate-500">Loading...</p>

  return <MemberList project={project} members={members.data} people={people.data} isAdmin={isAdmin} />
}
