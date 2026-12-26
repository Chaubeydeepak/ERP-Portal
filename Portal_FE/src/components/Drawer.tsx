import { useEffect, useRef, type ReactNode } from 'react'

type DrawerProps = {
  title: string
  onClose: () => void
  children: ReactNode
}

// A panel on the right. The native <dialog> traps the focus and handles the Esc key.
export function Drawer({ title, onClose, children }: DrawerProps) {
  const ref = useRef<HTMLDialogElement>(null)

  useEffect(() => {
    const dialog = ref.current
    dialog?.showModal()
    return () => dialog?.close()
  }, [])

  return (
    <dialog
      ref={ref}
      aria-label={title}
      onCancel={(event) => {
        event.preventDefault()
        onClose()
      }}
      // the browser can also close it by itself; then the app must know
      onClose={() => {
        if (!ref.current?.open) onClose()
      }}
      className="fixed inset-y-0 right-0 left-auto m-0 h-dvh max-h-none w-full max-w-md overflow-y-auto bg-white p-6 text-slate-800 shadow-xl backdrop:bg-black/40"
    >
      <div className="mb-5 flex items-start justify-between gap-4">
        <h2 className="text-lg font-semibold">{title}</h2>
        <button type="button" onClick={onClose} aria-label="Close" className="text-xl leading-none text-slate-500">
          ✕
        </button>
      </div>
      {children}
    </dialog>
  )
}
