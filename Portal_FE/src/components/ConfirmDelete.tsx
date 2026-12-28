import { useState } from 'react'
import { Button } from './Button.tsx'
import { FormError } from './FormError.tsx'

type ConfirmDeleteProps = {
  label: string
  question: string
  error: unknown
  pending: boolean
  onConfirm: () => void
}

// Two clicks, so nothing is deleted by mistake
export function ConfirmDelete({ label, question, error, pending, onConfirm }: ConfirmDeleteProps) {
  const [confirming, setConfirming] = useState(false)

  if (!confirming) {
    return (
      <Button variant="secondary" onClick={() => setConfirming(true)}>
        {label}
      </Button>
    )
  }

  return (
    <div>
      <p className="mb-3 text-sm">{question}</p>
      <FormError error={error} />
      <div className="flex gap-3">
        <Button variant="danger" disabled={pending} onClick={onConfirm}>
          Yes, delete
        </Button>
        <Button variant="secondary" onClick={() => setConfirming(false)}>
          Cancel
        </Button>
      </div>
    </div>
  )
}
