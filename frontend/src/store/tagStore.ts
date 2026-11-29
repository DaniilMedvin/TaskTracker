import { create } from 'zustand'
import { tagsApi } from '../api/tags'
import type { Tag } from '../types/tag'

interface TagState {
  tags: Tag[]
  fetchTags: () => Promise<void>
  renameTag: (id: number, name: string) => Promise<void>
  deleteTag: (id: number) => Promise<void>
}

export const useTagStore = create<TagState>((set, get) => ({
  tags: [],

  fetchTags: async () => {
    set({ tags: await tagsApi.getAll() })
  },

  renameTag: async (id, name) => {
    await tagsApi.rename(id, name)
    await get().fetchTags()
  },

  deleteTag: async (id) => {
    await tagsApi.remove(id)
    await get().fetchTags()
  },
}))
