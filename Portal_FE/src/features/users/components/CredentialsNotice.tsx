import { useState } from 'react'
import { Button } from '../../../components/Button.tsx'
import type { Credentials } from '../types.ts'

// Shown once after creating a user or resetting a password, in case the mail does not arrive
export function CredentialsNotice({ title, credentials }: { title: string; credentials: Credentials }) {
  const [copied, setCopied] = useState(false)

  const copy = async () => {
    await navigator.clipboard.writeText(`Login ID: ${credentials.email}\nTemporary password: ${credentials.password}`)
    setCopied(true)
  }

  return (
    <div role="status" className="rounded-md border border-green-300 bg-green-50 p-4 text-sm">
      <p className="mb-2 font-semibold">{title}</p>
      <p>Login ID: {credentials.email}</p>
      <p className="mb-3">
        Temporary password: <code className="font-semibold">{credentials.password}</code>
      </p>
      <p className="mb-3 text-slate-600">A mail is sent if email is set up. This password is not shown again.</p>
      <Button variant="secondary" onClick={copy}>
        {copied ? 'Copied ✓' : 'Copy'}
      </Button>
    </div>
  )
}
