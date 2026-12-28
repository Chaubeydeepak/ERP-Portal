type PaginationProps = {
  page: number
  pageSize: number
  totalCount: number
  onChange: (page: number) => void
}

const buttonClass = 'rounded-md border border-slate-300 px-3 py-1 hover:bg-slate-100 disabled:opacity-40'

export function Pagination({ page, pageSize, totalCount, onChange }: PaginationProps) {
  const pages = Math.ceil(totalCount / pageSize)
  if (pages <= 1 && page <= 1) return null

  return (
    <div className="mt-4 flex items-center justify-end gap-3 text-sm">
      <span className="text-slate-500">
        Page {page} of {pages}
      </span>
      <button type="button" className={buttonClass} disabled={page <= 1} onClick={() => onChange(page - 1)}>
        Previous
      </button>
      <button type="button" className={buttonClass} disabled={page >= pages} onClick={() => onChange(page + 1)}>
        Next
      </button>
    </div>
  )
}
