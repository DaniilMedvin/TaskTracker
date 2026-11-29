import { create } from 'zustand'
import { tasksApi } from '../api/tasks'
import type { PagedResponse } from '../types/api'
import type { CreateTaskPayload, StatusFilter, Task, TaskQuery, TaskSortBy, UpdateTaskPayload } from '../types/task'
import { getErrorMessages } from '../utils/apiError'
import { useTagStore } from './tagStore'

interface TaskState {
  query: TaskQuery
  result: PagedResponse<Task> | null
  isLoading: boolean
  error: string | null

  setSearch: (search: string) => void
  setStatus: (status: StatusFilter) => void
  toggleTagFilter: (tagId: number) => void
  removeTagFilter: (tagId: number) => void
  clearTagFilter: () => void
  setSort: (sortBy: TaskSortBy, sortDesc: boolean) => void
  setPage: (page: number) => void

  fetchTasks: () => Promise<void>
  createTask: (payload: CreateTaskPayload) => Promise<void>
  updateTask: (id: number, payload: UpdateTaskPayload) => Promise<void>
  toggleComplete: (task: Task) => Promise<void>
  deleteTask: (id: number) => Promise<void>
}

const initialQuery: TaskQuery = {
  page: 1,
  pageSize: 8,
  search: '',
  status: 'all',
  tagIds: [],
  sortBy: 'createdAt',
  sortDesc: true,
}

// Номер последнего запроса: ответы на устаревшие запросы отбрасываются
let latestRequest = 0

export const useTaskStore = create<TaskState>((set, get) => {
  // Любая смена фильтра возвращает на первую страницу
  const patchQuery = (patch: Partial<TaskQuery>) =>
    set((s) => ({ query: { ...s.query, page: 1, ...patch } }))

  const afterMutation = async () => {
    await Promise.all([get().fetchTasks(), useTagStore.getState().fetchTags()])
    // Сервер удаляет осиротевшие теги, их id убираются из фильтра
    const existing = new Set(useTagStore.getState().tags.map((t) => t.id))
    const { tagIds } = get().query
    if (tagIds.some((id) => !existing.has(id))) patchQuery({ tagIds: tagIds.filter((id) => existing.has(id)) })
  }

  return {
    query: initialQuery,
    result: null,
    isLoading: false,
    error: null,

    setSearch: (search) => patchQuery({ search }),
    setStatus: (status) => patchQuery({ status }),
    toggleTagFilter: (tagId) => {
      const { tagIds } = get().query
      patchQuery({ tagIds: tagIds.includes(tagId) ? tagIds.filter((id) => id !== tagId) : [...tagIds, tagId] })
    },
    removeTagFilter: (tagId) => {
      if (get().query.tagIds.includes(tagId)) get().toggleTagFilter(tagId)
    },
    clearTagFilter: () => patchQuery({ tagIds: [] }),
    setSort: (sortBy, sortDesc) => patchQuery({ sortBy, sortDesc }),
    setPage: (page) => set((s) => ({ query: { ...s.query, page } })),

    fetchTasks: async () => {
      const requestId = ++latestRequest
      const { query } = get()
      set({ isLoading: true, error: null })
      try {
        const result = await tasksApi.getPage(query)
        if (requestId !== latestRequest) return
        // Страница опустела после удаления, переходим на последнюю существующую
        if (result.items.length === 0 && query.page > 1 && result.totalPages > 0) {
          get().setPage(result.totalPages)
          return
        }
        set({ result, isLoading: false })
      } catch (e) {
        if (requestId !== latestRequest) return
        set({ error: getErrorMessages(e).join('. '), isLoading: false })
      }
    },

    createTask: async (payload) => {
      await tasksApi.create(payload)
      await afterMutation()
    },

    updateTask: async (id, payload) => {
      await tasksApi.update(id, payload)
      await afterMutation()
    },

    toggleComplete: async (task) => {
      if (task.isCompleted) {
        await tasksApi.update(task.id, {
          title: task.title,
          description: task.description,
          dueDate: task.dueDate,
          isCompleted: false,
          tags: task.tags.map((t) => t.name),
        })
      } else {
        await tasksApi.complete(task.id)
      }
      await get().fetchTasks()
    },

    deleteTask: async (id) => {
      await tasksApi.remove(id)
      await afterMutation()
    },
  }
})
