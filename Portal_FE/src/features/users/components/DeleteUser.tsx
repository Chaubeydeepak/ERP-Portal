import { useState } from 'react'
import { Button } from '../../../components/Button.tsx'
import { deleteUser } from '../api.ts'
import { useUserMutation } from '../queries.ts'
import type { User } from '../types.ts'
import { FormError } from './FormError.tsx'

// Two clicks, so a user is not deleted by mistake
export function DeleteUser({ user, onDeleted }: { user: User; onDeleted: () => void }) {
  const [confirming, setConfirming] = useState(false)
  const remove = useUserMutation(() => deleteUser(user.number))

  if (!confirming) {
    return (
      <Button variant="secondary" onClick={() => setConfirming(true)}>
        Delete user
      </Button>
    )
  }

  return (
    <div>
      <p className="mb-3 text-sm">Delete {user.fullName}? They will not be able to log in.</p>
      <FormError error={remove.error} />
      <div className="flex gap-3">
        <Button
          variant="danger"
          disabled={remove.isPending}
          onClick={() => remove.mutate(undefined, { onSuccess: onDeleted })}
        >
          Yes, delete
        </Button>
        <Button variant="secondary" onClick={() => setConfirming(false)}>
          Cancel
        </Button>
      </div>
    </div>
  )
}
