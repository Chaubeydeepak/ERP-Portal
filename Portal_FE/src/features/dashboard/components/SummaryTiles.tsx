import { ErrorMessage } from '../../../components/ErrorMessage.tsx'
import { useMySummary } from '../../tasks/queries.ts'
import type { TaskView } from '../../tasks/types.ts'
import { views } from '../views.ts'
import { StatTile } from './StatTile.tsx'

type SummaryTilesProps = {
  selected: TaskView
  onSelect: (view: TaskView) => void
}

export function SummaryTiles({ selected, onSelect }: SummaryTilesProps) {
  const { data, error, refetch } = useMySummary()

  return (
    <>
      {error && <ErrorMessage error={error} onRetry={refetch} />}
      <div className="grid grid-cols-2 gap-3 md:grid-cols-3 xl:grid-cols-5">
        {views.map(({ view, label, count }) => (
          <StatTile
            key={view}
            label={label}
            value={data?.[count]}
            selected={view === selected}
            warn={view === 'overdue' && (data?.overdue ?? 0) > 0}
            onSelect={() => onSelect(view)}
          />
        ))}
      </div>
    </>
  )
}
