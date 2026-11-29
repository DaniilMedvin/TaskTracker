import { isAxiosError } from 'axios'
import type { ProblemDetails } from '../types/api'

// Ошибки сервера в список строк для показа пользователю
export function getErrorMessages(error: unknown): string[] {
  if (isAxiosError<ProblemDetails>(error)) {
    const data = error.response?.data
    if (data?.errors) return Object.values(data.errors).flat()
    if (data?.title) return [data.title]
    if (!error.response) return ['Сервер недоступен']
  }
  return ['Что-то пошло не так']
}
