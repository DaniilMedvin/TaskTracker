import { CalendarClock, Check, Pencil, Trash2 } from 'lucide-react'
import { useEffect, useState } from 'react'
import type { Task } from '../types/task'
import { formatDate, isOverdue } from '../utils/date'
import { TagChip } from './TagChip'

interface TaskCardProps {
  task: Task
  activeTagIds: number[]
  onToggle: () => void
  onEdit: () => void
  onDelete: () => void
  onTagClick: (tagId: number) => void
}

export function TaskCard({ task, activeTagIds, onToggle, onEdit, onDelete, onTagClick }: TaskCardProps) {
  const [confirming, setConfirming] = useState(false)
  const overdue = isOverdue(task.dueDate, task.isCompleted)

  // Подтверждение удаления сбрасывается само через 3 секунды
  useEffect(() => {
    if (!confirming) return
    const timer = setTimeout(() => setConfirming(false), 3000)
    return () => clearTimeout(timer)
  }, [confirming])

  return (
    <article className={`task glass${task.isCompleted ? ' task--done' : ''}`}>
      <button
        type="button"
        className="task__check"
        onClick={onToggle}
        aria-pressed={task.isCompleted}
        aria-label={task.isCompleted ? 'Вернуть в работу' : 'Отметить выполненной'}
      >
        {task.isCompleted && <Check size={16} strokeWidth={3} />}
      </button>

      <div className="task__content">
        <h3 className="task__title">{task.title}</h3>
        {task.description && <p className="task__description">{task.description}</p>}

        <div className="task__meta">
          {task.dueDate && (
            <span className={`due${overdue ? ' due--overdue' : ''}`}>
              <CalendarClock size={14} aria-hidden />
              {overdue && 'Просрочено · '}
              {formatDate(task.dueDate)}
            </span>
          )}
          {task.tags.map((tag) => (
            <TagChip
              key={tag.id}
              name={tag.name}
              active={activeTagIds.includes(tag.id)}
              onClick={() => onTagClick(tag.id)}
            />
          ))}
        </div>
      </div>

      <div className="task__actions">
        <button type="button" className="icon-btn" onClick={onEdit} aria-label="Редактировать">
          <Pencil size={16} />
        </button>
        {confirming ? (
          <button type="button" className="btn btn--danger btn--sm" onClick={onDelete}>
            Удалить?
          </button>
        ) : (
          <button type="button" className="icon-btn icon-btn--danger" onClick={() => setConfirming(true)} aria-label="Удалить">
            <Trash2 size={16} />
          </button>
        )}
      </div>
    </article>
  )
}
