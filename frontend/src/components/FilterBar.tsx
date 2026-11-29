import { ArrowDownWideNarrow, ArrowUpNarrowWide, Search } from 'lucide-react'
import { useEffect, useState } from 'react'
import { useDebounce } from '../hooks/useDebounce'
import { useTagStore } from '../store/tagStore'
import { useTaskStore } from '../store/taskStore'
import type { StatusFilter, TaskSortBy } from '../types/task'
import { TagChip } from './TagChip'

const statuses: { value: StatusFilter; label: string }[] = [
  { value: 'all', label: 'Все' },
  { value: 'active', label: 'Активные' },
  { value: 'completed', label: 'Готовые' },
]

const sorts: { value: TaskSortBy; label: string }[] = [
  { value: 'createdAt', label: 'По созданию' },
  { value: 'dueDate', label: 'По сроку' },
  { value: 'title', label: 'По названию' },
]

export function FilterBar() {
  const query = useTaskStore((s) => s.query)
  const setSearch = useTaskStore((s) => s.setSearch)
  const setStatus = useTaskStore((s) => s.setStatus)
  const setSort = useTaskStore((s) => s.setSort)
  const toggleTagFilter = useTaskStore((s) => s.toggleTagFilter)
  const clearTagFilter = useTaskStore((s) => s.clearTagFilter)
  const tags = useTagStore((s) => s.tags)

  const [searchInput, setSearchInput] = useState(query.search)
  const debouncedSearch = useDebounce(searchInput)

  useEffect(() => {
    if (debouncedSearch !== query.search) setSearch(debouncedSearch)
  }, [debouncedSearch, query.search, setSearch])

  return (
    <section className="filters glass" aria-label="Фильтры">
      <div className="filters__row">
        <label className="search">
          <Search size={18} aria-hidden />
          <span className="sr-only">Поиск</span>
          <input
            type="search"
            placeholder="Поиск по названию и описанию"
            value={searchInput}
            onChange={(e) => setSearchInput(e.target.value)}
          />
        </label>

        <div className="segmented" role="group" aria-label="Статус">
          {statuses.map((s) => (
            <button
              key={s.value}
              type="button"
              className={query.status === s.value ? 'is-active' : ''}
              aria-pressed={query.status === s.value}
              onClick={() => setStatus(s.value)}
            >
              {s.label}
            </button>
          ))}
        </div>

        <div className="sort">
          <label className="sr-only" htmlFor="sort-by">Сортировка</label>
          <select id="sort-by" value={query.sortBy} onChange={(e) => setSort(e.target.value as TaskSortBy, query.sortDesc)}>
            {sorts.map((s) => <option key={s.value} value={s.value}>{s.label}</option>)}
          </select>
          <button
            type="button"
            className="icon-btn"
            onClick={() => setSort(query.sortBy, !query.sortDesc)}
            aria-label={query.sortDesc ? 'По убыванию' : 'По возрастанию'}
            title={query.sortDesc ? 'По убыванию' : 'По возрастанию'}
          >
            {query.sortDesc ? <ArrowDownWideNarrow size={18} /> : <ArrowUpNarrowWide size={18} />}
          </button>
        </div>
      </div>

      {tags.length > 0 && (
        <div className="filters__tags">
          {tags.map((tag) => (
            <TagChip
              key={tag.id}
              name={tag.name}
              active={query.tagIds.includes(tag.id)}
              onClick={() => toggleTagFilter(tag.id)}
            />
          ))}
          {query.tagIds.length > 0 && (
            <button type="button" className="link-btn" onClick={clearTagFilter}>Сбросить</button>
          )}
        </div>
      )}
    </section>
  )
}
