import type { PagedResponse } from '../types/api'
import type { CreateTaskPayload, Task, TaskQuery, UpdateTaskPayload } from '../types/task'
import { api } from './client'

const toParams = (q: TaskQuery) => ({
  page: q.page,
  pageSize: q.pageSize,
  search: q.search.trim() || undefined,
  isCompleted: q.status === 'all' ? undefined : q.status === 'completed',
  tagIds: q.tagIds.length ? q.tagIds : undefined,
  sortBy: q.sortBy,
  sortDesc: q.sortDesc,
})

export const tasksApi = {
  getPage: async (query: TaskQuery) =>
    (await api.get<PagedResponse<Task>>('/tasks', { params: toParams(query) })).data,

  create: async (payload: CreateTaskPayload) => (await api.post<Task>('/tasks', payload)).data,

  update: async (id: number, payload: UpdateTaskPayload) => {
    await api.put(`/tasks/${id}`, payload)
  },

  complete: async (id: number) => {
    await api.patch(`/tasks/${id}/complete`)
  },

  remove: async (id: number) => {
    await api.delete(`/tasks/${id}`)
  },
}
