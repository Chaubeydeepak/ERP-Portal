import type { User } from '../types.ts'

type UsersTableProps = {
  users: User[]
  canManage: (user: User) => boolean
  onManage: (user: User) => void
}

export function UsersTable({ users, canManage, onManage }: UsersTableProps) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full text-left text-sm">
        <thead className="border-b border-slate-200 text-slate-500">
          <tr>
            <th className="py-2 pr-4 font-medium">No</th>
            <th className="py-2 pr-4 font-medium">Name</th>
            <th className="py-2 pr-4 font-medium">Email</th>
            <th className="py-2 pr-4 font-medium">Role</th>
            <th className="py-2 pr-4 font-medium">Status</th>
            <th className="py-2">
              <span className="sr-only">Actions</span>
            </th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {users.map((user) => (
            <tr key={user.number}>
              <td className="py-3 pr-4 text-slate-500">{user.number}</td>
              <td className="py-3 pr-4">{user.fullName}</td>
              <td className="py-3 pr-4 text-slate-600">{user.email}</td>
              <td className="py-3 pr-4">{user.roles.join(', ')}</td>
              <td className="py-3 pr-4 whitespace-nowrap">
                <span className={user.isActive ? 'text-green-700' : 'text-slate-500'}>
                  {user.isActive ? 'Active' : 'Inactive'}
                </span>
                {user.mustChangePassword && <span className="block text-xs text-amber-700">Temporary password</span>}
              </td>
              <td className="py-3 text-right">
                {canManage(user) && (
                  <button type="button" onClick={() => onManage(user)} className="font-medium text-indigo-600 hover:underline">
                    Manage
                  </button>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
