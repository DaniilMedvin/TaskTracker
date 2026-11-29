const pad = (n: number) => String(n).padStart(2, '0')

// ISO-строка в UTC → значение для <input type="datetime-local"> в местном времени
export function toInputValue(iso: string | null): string {
  if (!iso) return ''
  const d = new Date(iso)
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`
}

// Местное время из инпута → ISO в UTC с Z
export function fromInputValue(value: string): string | null {
  return value ? new Date(value).toISOString() : null
}

export function formatDate(iso: string): string {
  return new Date(iso).toLocaleString('ru-RU', {
    day: 'numeric',
    month: 'short',
    hour: '2-digit',
    minute: '2-digit',
  })
}

export function isOverdue(iso: string | null, completed: boolean): boolean {
  return !completed && iso !== null && new Date(iso).getTime() < Date.now()
}
