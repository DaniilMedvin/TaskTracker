import type { Tag } from '../types/tag'
import { api } from './client'

export const tagsApi = {
  getAll: async () => (await api.get<Tag[]>('/tags')).data,

  create: async (name: string) => (await api.post<Tag>('/tags', { name })).data,

  rename: async (id: number, name: string) => {
    await api.put(`/tags/${id}`, { name })
  },

  remove: async (id: number) => {
    await api.delete(`/tags/${id}`)
  },
}
