type StatTileProps = {
  label: string
  value: number | undefined
  selected: boolean
  warn: boolean
  onSelect: () => void
}

// A number that is also a button. The warning has a sign and text, not only a colour.
export function StatTile({ label, value, selected, warn, onSelect }: StatTileProps) {
  return (
    <button
      type="button"
      onClick={onSelect}
      aria-pressed={selected}
      className={`rounded-lg border bg-white p-4 text-left shadow-sm hover:border-indigo-400 ${
        selected ? 'border-indigo-600 ring-2 ring-indigo-200' : 'border-slate-200'
      }`}
    >
      <span className="block text-sm text-slate-500">{label}</span>
      <span className="mt-1 block text-3xl font-semibold">{value ?? '–'}</span>
      {warn && <span className="mt-1 block text-xs font-medium text-red-700">⚠ Needs attention</span>}
    </button>
  )
}
