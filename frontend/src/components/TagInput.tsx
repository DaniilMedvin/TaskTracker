import { useId, useState, type KeyboardEvent } from 'react'
import type { Tag } from '../types/tag'
import { LIMITS } from '../utils/validation'
import { TagChip } from './TagChip'

interface TagInputProps {
  value: string[]
  onChange: (tags: string[]) => void
  suggestions: Tag[]
  inputId: string
}

export function TagInput({ value, onChange, suggestions, inputId }: TagInputProps) {
  const [draft, setDraft] = useState('')
  const listId = useId()

  const has = (name: string) => value.some((t) => t.toLowerCase() === name.toLowerCase())

  const commit = () => {
    const name = draft.trim()
    if (name && !has(name)) onChange([...value, name])
    setDraft('')
  }

  const onKeyDown = (e: KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Enter' || e.key === ',') {
      e.preventDefault()
      commit()
    } else if (e.key === 'Backspace' && !draft && value.length) {
      onChange(value.slice(0, -1))
    }
  }

  return (
    <div className="tag-input field__control">
      {value.map((name) => (
        <TagChip key={name.toLowerCase()} name={name} onRemove={() => onChange(value.filter((t) => t !== name))} />
      ))}
      <input
        id={inputId}
        list={listId}
        value={draft}
        maxLength={LIMITS.tag}
        placeholder={value.length ? '' : 'работа, дом…'}
        onChange={(e) => setDraft(e.target.value)}
        onKeyDown={onKeyDown}
        onBlur={commit}
      />
      <datalist id={listId}>
        {suggestions.filter((t) => !has(t.name)).map((t) => (
          <option key={t.id} value={t.name} />
        ))}
      </datalist>
    </div>
  )
}
