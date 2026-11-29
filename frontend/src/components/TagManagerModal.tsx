import { Check, Pencil, Trash2, X } from 'lucide-react'
import { useState } from 'react'
import { useTagStore } from '../store/tagStore'
import { useTaskStore } from '../store/taskStore'
import type { Tag } from '../types/tag'
import { getErrorMessages } from '../utils/apiError'
import { LIMITS, validateTagName } from '../utils/validation'
import { Modal } from './Modal'

interface TagManagerModalProps {
  open: boolean
  onClose: () => void
}

function TagRow({ tag, onError }: { tag: Tag; onError: (msg: string | null) => void }) {
  const renameTag = useTagStore((s) => s.renameTag)
  const deleteTag = useTagStore((s) => s.deleteTag)
  const fetchTasks = useTaskStore((s) => s.fetchTasks)
  const removeTagFilter = useTaskStore((s) => s.removeTagFilter)
  const [editing, setEditing] = useState(false)
  const [name, setName] = useState(tag.name)

  const save = async () => {
    const error = validateTagName(name)
    if (error) return onError(error)
    try {
      await renameTag(tag.id, name.trim())
      await fetchTasks()
      setEditing(false)
      onError(null)
    } catch (e) {
      onError(getErrorMessages(e).join('. '))
    }
  }

  const remove = async () => {
    try {
      await deleteTag(tag.id)
      removeTagFilter(tag.id)
      await fetchTasks()
      onError(null)
    } catch (e) {
      onError(getErrorMessages(e).join('. '))
    }
  }

  if (editing) {
    return (
      <li className="tag-row">
        <input
          className="field__control"
          value={name}
          maxLength={LIMITS.tag}
          autoFocus
          aria-label="Новое имя тега"
          onChange={(e) => setName(e.target.value)}
          onKeyDown={(e) => {
            if (e.key === 'Enter') save()
            if (e.key === 'Escape') {
              e.stopPropagation()
              setEditing(false)
            }
          }}
        />
        <button type="button" className="icon-btn" onClick={save} aria-label="Сохранить"><Check size={16} /></button>
        <button type="button" className="icon-btn" onClick={() => { setName(tag.name); setEditing(false) }} aria-label="Отмена"><X size={16} /></button>
      </li>
    )
  }

  return (
    <li className="tag-row">
      <span className="tag-row__name">#{tag.name}</span>
      <button type="button" className="icon-btn" onClick={() => setEditing(true)} aria-label={`Переименовать ${tag.name}`}><Pencil size={16} /></button>
      <button type="button" className="icon-btn icon-btn--danger" onClick={remove} aria-label={`Удалить ${tag.name}`}><Trash2 size={16} /></button>
    </li>
  )
}

export function TagManagerModal({ open, onClose }: TagManagerModalProps) {
  const tags = useTagStore((s) => s.tags)
  const [error, setError] = useState<string | null>(null)

  return (
    <Modal open={open} title="Теги" onClose={onClose}>
      <p className="field__hint">Удаление тега снимает его со всех задач. Сами задачи остаются.</p>
      {tags.length === 0 ? (
        <p className="muted">Тегов пока нет. Добавьте их при создании задачи.</p>
      ) : (
        <ul className="tag-list">
          {tags.map((tag) => <TagRow key={tag.id} tag={tag} onError={setError} />)}
        </ul>
      )}
      {error && <div className="alert" role="alert"><p>{error}</p></div>}
    </Modal>
  )
}
