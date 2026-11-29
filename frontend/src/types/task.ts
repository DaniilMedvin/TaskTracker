import type { Tag } from './tag'

export interface Task {
  id: number
  title: string
  description: string | null
  dueDate: string | null
  isCompleted: boolean
  createdAt: string
  tags: Tag[]
}

export interface CreateTaskPayload {
  title: string
  description: string | null
  dueDate: string | null
  tags: string[]
}

export interface UpdateTaskPayload extends CreateTaskPayload {
  isCompleted: boolean
}

export type TaskSortBy = 'createdAt' | 'dueDate' | 'title'

export type StatusFilter = 'all' | 'active' | 'completed'

export interface TaskQuery {
  page: number
  pageSize: number
  search: string
  status: StatusFilter
  tagIds: number[]
  sortBy: TaskSortBy
  sortDesc: boolean
}
