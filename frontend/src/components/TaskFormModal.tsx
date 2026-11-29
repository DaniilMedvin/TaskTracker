import { useState, type FormEvent } from 'react'
import { useTagStore } from '../store/tagStore'
import { useTaskStore } from '../store/taskStore'
import type { Task } from '../types/task'
import { getErrorMessages } from '../utils/apiError'
import { fromInputValue, toInputValue } from '../utils/date'
import { LIMITS, validateTask } from '../utils/validation'
import { Modal } from './Modal'
import { TagInput } from './TagInput'

interface TaskFormModalProps {
  open: boolean
  task: Task | null
  onClose: () => void
}

export function TaskFormModal({ open, task, onClose }: TaskFormModalProps) {
  return (
    <Modal open={open} title={task ? 'Редактировать задачу' : 'Новая задача'} onClose={onClose}>
      <TaskForm key={task?.id ?? 'new'} task={task} onClose={onClose} />
    </Modal>
  )
}

// Монтируется заново при каждом открытии окна, поэтому начальные значения берутся из task
function TaskForm({ task, onClose }: Omit<TaskFormModalProps, 'open'>) {
  const tags = useTagStore((s) => s.tags)
  const createTask = useTaskStore((s) => s.createTask)
  const updateTask = useTaskStore((s) => s.updateTask)

  const [title, setTitle] = useState(task?.title ?? '')
  const [description, setDescription] = useState(task?.description ?? '')
  const [due, setDue] = useState(() => toInputValue(task?.dueDate ?? null))
  const [tagNames, setTagNames] = useState(() => task?.tags.map((t) => t.name) ?? [])
  const [isCompleted, setIsCompleted] = useState(task?.isCompleted ?? false)
  const [errors, setErrors] = useState<ReturnType<typeof validateTask>>({})
  const [serverErrors, setServerErrors] = useState<string[]>([])
  const [saving, setSaving] = useState(false)

  const onSubmit = async (e: FormEvent) => {
    e.preventDefault()
    const payload = {
      title: title.trim(),
      description: description.trim() || null,
      dueDate: fromInputValue(due),
      tags: tagNames,
    }
    const found = validateTask(payload)
    setErrors(found)
    if (Object.keys(found).length) return

    setSaving(true)
    setServerErrors([])
    try {
      if (task) await updateTask(task.id, { ...payload, isCompleted })
      else await createTask(payload)
      onClose()
    } catch (err) {
      setServerErrors(getErrorMessages(err))
    } finally {
      setSaving(false)
    }
  }

  return (
    <form className="form" onSubmit={onSubmit} noValidate>
      <div className="field">
        <label htmlFor="task-title">Название</label>
        <input
          id="task-title"
          className="field__control"
          value={title}
          maxLength={LIMITS.title}
          autoFocus
          aria-invalid={!!errors.title}
          aria-describedby={errors.title ? 'task-title-error' : undefined}
          onChange={(e) => {
            setTitle(e.target.value)
            setErrors((prev) => ({ ...prev, title: undefined }))
          }}
        />
        {errors.title && <p id="task-title-error" className="field__error">{errors.title}</p>}
      </div>

      <div className="field">
        <label htmlFor="task-description">Описание</label>
        <textarea
          id="task-description"
          className="field__control"
          rows={3}
          value={description}
          maxLength={LIMITS.description}
          aria-invalid={!!errors.description}
          onChange={(e) => {
            setDescription(e.target.value)
            setErrors((prev) => ({ ...prev, description: undefined }))
          }}
        />
        <p className="field__hint">{description.length} / {LIMITS.description}</p>
        {errors.description && <p className="field__error">{errors.description}</p>}
      </div>

      <div className="field">
        <label htmlFor="task-due">Срок</label>
        <input
          id="task-due"
          type="datetime-local"
          className="field__control"
          value={due}
          onChange={(e) => setDue(e.target.value)}
        />
      </div>

      <div className="field">
        <label htmlFor="task-tags">Теги</label>
        <TagInput
          inputId="task-tags"
          value={tagNames}
          onChange={(next) => {
            setTagNames(next)
            setErrors((prev) => ({ ...prev, tags: undefined }))
          }}
          suggestions={tags}
        />
        <p className="field__hint">Enter или запятая, чтобы добавить</p>
        {errors.tags && <p className="field__error">{errors.tags}</p>}
      </div>

      {task && (
        <label className="checkbox">
          <input type="checkbox" checked={isCompleted} onChange={(e) => setIsCompleted(e.target.checked)} />
          Выполнена
        </label>
      )}

      {serverErrors.length > 0 && (
        <div className="alert" role="alert">
          {serverErrors.map((m) => <p key={m}>{m}</p>)}
        </div>
      )}

      <footer className="form__actions">
        <button type="button" className="btn btn--ghost" onClick={onClose}>Отмена</button>
        <button type="submit" className="btn btn--primary" disabled={saving}>
          {saving ? 'Сохранение…' : task ? 'Сохранить' : 'Создать'}
        </button>
      </footer>
    </form>
  )
}
