import type { Ref, SelectHTMLAttributes } from 'react'

type SelectFieldProps = SelectHTMLAttributes<HTMLSelectElement> & {
  label: string
  name: string
  ref?: Ref<HTMLSelectElement>
}

export function SelectField({ label, name, children, ...props }: SelectFieldProps) {
  return (
    <div className="mb-4">
      <label htmlFor={name} className="mb-1 block text-sm font-medium">
        {label}
      </label>
      <select id={name} name={name} className="w-full rounded-md border border-slate-300 bg-white px-3 py-2" {...props}>
        {children}
      </select>
    </div>
  )
}
