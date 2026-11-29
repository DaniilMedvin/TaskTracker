import { useEffect } from 'react'
import { useTagStore } from '../store/tagStore'
import { useTaskStore } from '../store/taskStore'

// Перезагружает список при каждом изменении запроса
export function useTasks() {
  const query = useTaskStore((s) => s.query)
  const fetchTasks = useTaskStore((s) => s.fetchTasks)
  const fetchTags = useTagStore((s) => s.fetchTags)

  useEffect(() => {
    fetchTasks()
  }, [query, fetchTasks])

  useEffect(() => {
    fetchTags().catch(() => {})
  }, [fetchTags])
}
