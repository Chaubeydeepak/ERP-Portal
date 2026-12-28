import { ConfirmDelete } from '../../../components/ConfirmDelete.tsx'
import { deleteUser } from '../api.ts'
import { useUserMutation } from '../queries.ts'
import type { User } from '../types.ts'

export function DeleteUser({ user, onDeleted }: { user: User; onDeleted: () => void }) {
  const remove = useUserMutation(() => deleteUser(user.number))

  return (
    <ConfirmDelete
      label="Delete user"
      question={`Delete ${user.fullName}? They will not be able to log in.`}
      error={remove.error}
      pending={remove.isPending}
      onConfirm={() => remove.mutate(undefined, { onSuccess: onDeleted })}
    />
  )
}
