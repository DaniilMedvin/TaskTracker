import type { CreateTaskPayload } from '../types/task'

export const LIMITS = { title: 200, description: 400, tag: 50 } as const

// Те же правила, что у FluentValidation на сервере
export function validateTask(p: CreateTaskPayload): Partial<Record<'title' | 'description' | 'tags', string>> {
  const errors: Partial<Record<'title' | 'description' | 'tags', string>> = {}
  if (!p.title.trim()) errors.title = 'Введите название'
  else if (p.title.length > LIMITS.title) errors.title = `Не длиннее ${LIMITS.title} символов`
  if ((p.description ?? '').length > LIMITS.description)
    errors.description = `Не длиннее ${LIMITS.description} символов`
  const lowered = p.tags.map((t) => t.trim().toLowerCase())
  if (new Set(lowered).size !== lowered.length) errors.tags = 'Теги не должны повторяться'
  return errors
}

export function validateTagName(name: string): string | null {
  const trimmed = name.trim()
  if (!trimmed) return 'Введите имя тега'
  if (trimmed.length > LIMITS.tag) return `Не длиннее ${LIMITS.tag} символов`
  return null
}
