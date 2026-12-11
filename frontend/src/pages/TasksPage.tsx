import { AlertCircle, Inbox, Plus, Tags } from 'lucide-react'
import { useState } from 'react'
import { FilterBar } from '../components/FilterBar'
import { Pagination } from '../components/Pagination'
import { TagManagerModal } from '../components/TagManagerModal'
import { TaskCard } from '../components/TaskCard'
import { TaskFormModal } from '../components/TaskFormModal'
import { useTasks } from '../hooks/useTasks'
import { useTaskStore } from '../store/taskStore'
import type { Task } from '../types/task'
import { getErrorMessages } from '../utils/apiError'

export function TasksPage() {
  useTasks()
  const query = useTaskStore((s) => s.query)
  const result = useTaskStore((s) => s.result)
  const isLoading = useTaskStore((s) => s.isLoading)
  const error = useTaskStore((s) => s.error)
  const setPage = useTaskStore((s) => s.setPage)
  const toggleTagFilter = useTaskStore((s) => s.toggleTagFilter)
  const toggleComplete = useTaskStore((s) => s.toggleComplete)
  const deleteTask = useTaskStore((s) => s.deleteTask)
  const fetchTasks = useTaskStore((s) => s.fetchTasks)

  const [formOpen, setFormOpen] = useState(false)
  const [editing, setEditing] = useState<Task | null>(null)
  const [tagsOpen, setTagsOpen] = useState(false)
  const [actionError, setActionError] = useState<string | null>(null)

  // Ошибки быстрых действий показываются баннером, список остаётся на месте
  const run = (action: () => Promise<void>) => {
    setActionError(null)
    action().catch((e) => setActionError(getErrorMessages(e).join('. ')))
  }

  const openCreate = () => {
    setEditing(null)
    setFormOpen(true)
  }

  const openEdit = (task: Task) => {
    setEditing(task)
    setFormOpen(true)
  }

  const items = result?.items ?? []
  const firstLoad = isLoading && !result

  return (
    <div className="page">
      <header className="page__header">
        <div>
          <h1>Задачи</h1>
          <p className="page__count">
            {result && (
              <>
                <strong>{result.totalCount}</strong> {plural(result.totalCount)}
              </>
            )}
          </p>
        </div>
        <div className="page__actions">
          <button type="button" className="btn btn--ghost" onClick={() => setTagsOpen(true)}>
            <Tags size={18} aria-hidden /> Теги
          </button>
          <button type="button" className="btn btn--primary" onClick={openCreate}>
            <Plus size={18} aria-hidden /> Новая задача
          </button>
        </div>
      </header>

      <FilterBar />

      {actionError && (
        <div className="alert" role="alert">
          <p>{actionError}</p>
        </div>
      )}

      <main className={`task-list${isLoading && result ? ' is-refreshing' : ''}`} aria-busy={isLoading}>
        {error && (
          <div className="state surface" role="alert">
            <AlertCircle size={28} aria-hidden />
            <p>{error}</p>
            <button type="button" className="btn btn--ghost" onClick={fetchTasks}>Повторить</button>
          </div>
        )}

        {!error && firstLoad && Array.from({ length: 4 }, (_, i) => <div key={i} className="task skeleton" />)}

        {!error && !firstLoad && items.length === 0 && (
          <div className="state surface">
            <Inbox size={28} aria-hidden />
            <p>Задач не найдено</p>
            <button type="button" className="btn btn--primary" onClick={openCreate}>
              <Plus size={18} aria-hidden /> Создать задачу
            </button>
          </div>
        )}

        {!error && items.map((task) => (
          <TaskCard
            key={task.id}
            task={task}
            activeTagIds={query.tagIds}
            onToggle={() => run(() => toggleComplete(task))}
            onEdit={() => openEdit(task)}
            onDelete={() => run(() => deleteTask(task.id))}
            onTagClick={toggleTagFilter}
          />
        ))}
      </main>

      {result && result.totalCount > 0 && (
        <footer className="page__footer">
          <p className="muted">Страница {query.page} из {result.totalPages}</p>
          <Pagination page={query.page} totalPages={result.totalPages} onChange={setPage} />
        </footer>
      )}

      <TaskFormModal open={formOpen} task={editing} onClose={() => setFormOpen(false)} />
      <TagManagerModal open={tagsOpen} onClose={() => setTagsOpen(false)} />
    </div>
  )
}

function plural(n: number): string {
  const mod10 = n % 10
  const mod100 = n % 100
  if (mod10 === 1 && mod100 !== 11) return 'задача'
  if (mod10 >= 2 && mod10 <= 4 && (mod100 < 12 || mod100 > 14)) return 'задачи'
  return 'задач'
}
