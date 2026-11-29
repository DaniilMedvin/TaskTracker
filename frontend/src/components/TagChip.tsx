import { X } from 'lucide-react'

interface TagChipProps {
  name: string
  active?: boolean
  onClick?: () => void
  onRemove?: () => void
}

export function TagChip({ name, active = false, onClick, onRemove }: TagChipProps) {
  return (
    <span className={`chip${active ? ' chip--active' : ''}`}>
      {onClick ? (
        <button type="button" className="chip__label" onClick={onClick} aria-pressed={active}>
          #{name}
        </button>
      ) : (
        <span className="chip__label">#{name}</span>
      )}
      {onRemove && (
        <button type="button" className="chip__remove" onClick={onRemove} aria-label={`Убрать тег ${name}`}>
          <X size={12} />
        </button>
      )}
    </span>
  )
}
