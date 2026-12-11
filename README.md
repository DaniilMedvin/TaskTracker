# Task Tracker

Трекер задач с тегами, фильтрами и пагинацией. Бэкенд на ASP.NET Core Web API с PostgreSQL,
фронтенд на React + TypeScript в тёмном минималистичном стиле.

![Список задач](docs/screenshots/tasks.png)

## Возможности

- **Задачи:** создание, редактирование, отметка о выполнении, удаление. У задачи есть название,
  описание, срок со временем и теги. Просроченные сроки подсвечиваются.
- **Теги:** задаются списком имён прямо в задаче. Существующий тег находится без учёта регистра,
  новый создаётся автоматически. Тег, который больше ни к одной задаче не привязан, удаляется сам.
  Есть отдельное окно управления: переименование и удаление.
- **Поиск и фильтры:** поиск по названию и описанию, фильтр по статусу и по нескольким тегам сразу.
- **Сортировка и пагинация:** по дате создания, сроку или названию, в обе стороны.
- **Валидация на двух уровнях:** FluentValidation на сервере и те же правила на клиенте.
  Ошибки возвращаются в едином формате `ValidationProblemDetails`.
- **Адаптивная вёрстка:** от 375px, с поддержкой клавиатуры и `prefers-reduced-motion`.

| Фильтр по тегу | Новая задача |
|---|---|
| ![Фильтр](docs/screenshots/filter.png) | ![Форма](docs/screenshots/create.png) |

| Управление тегами | Телефон |
|---|---|
| ![Теги](docs/screenshots/tags.png) | <img src="docs/screenshots/mobile.png" alt="Мобильная версия" width="300" /> |

## Стек

**Backend:** ASP.NET Core Web API (.NET 10, контроллеры), EF Core + PostgreSQL (Npgsql),
FluentValidation, xUnit.

**Frontend:** React 19, TypeScript, Vite, Zustand, axios, lucide-react.

**Инфраструктура:** PostgreSQL 17 в Docker Compose.

## Архитектура

```
Frontend                                   Backend
[TasksPage] → [taskStore] → axios ──/api──→ [Controller] → [Service] → [Repository] → PostgreSQL
                                              ↑
                                  FluentValidation (action filter)
```

```
TaskTracker/            — Web API
├── Controllers/        — TasksController, TagsController
├── DTOs/               — запросы, ответы, TaskQuery, PagedResponse
├── Services/           — бизнес-логика: теги по имени, удаление осиротевших тегов
├── Repositories/       — доступ к БД, фильтрация и пагинация в IQueryable
├── Validators/         — правила FluentValidation
├── Filters/            — action filter валидации
├── Mappings/           — сущность → DTO
├── Converters/         — все даты в JSON в UTC
└── Data/               — AppDbContext, миграции
TaskTracker.Tests/      — xUnit: сервисы на ручных заглушках, валидаторы, маппинг
frontend/src/
├── api/  store/  hooks/  components/  pages/  types/  utils/
```

## API

| Метод | Адрес | Ответ |
|---|---|---|
| GET | `/api/tasks?page=&pageSize=&search=&isCompleted=&tagIds=&sortBy=&sortDesc=` | 200, страница задач |
| GET | `/api/tasks/{id}` | 200 / 404 |
| POST | `/api/tasks` | 201 + `Location` / 400 |
| PUT | `/api/tasks/{id}` | 204 / 400 / 404 |
| PATCH | `/api/tasks/{id}/complete` | 204 / 404 |
| DELETE | `/api/tasks/{id}` | 204 / 404 |
| GET | `/api/tags` | 200 |
| POST | `/api/tags` | 201 / 400 / 409 |
| PUT | `/api/tags/{id}` | 204 / 400 / 404 / 409 |
| DELETE | `/api/tags/{id}` | 204 / 404 |

Пример тела задачи:

```json
{
  "title": "Подготовить отчёт",
  "description": "Свести выручку по отделам",
  "dueDate": "2026-12-03T09:00:00Z",
  "tags": ["работа", "срочно"]
}
```

`tagIds` передаётся повтором параметра: `?tagIds=1&tagIds=2`. В выборку попадают задачи,
у которых есть все выбранные теги.

## Запуск

Нужны .NET 10 SDK, Node.js 22+ и Docker.

**1. База данных.** Скопируйте `.env.example` в `.env`, задайте пароль и поднимите контейнер.
Он слушает порт 5433:

```bash
docker compose up -d
```

**2. Строка подключения** хранится в User Secrets, а не в репозитории:

```bash
cd TaskTracker
dotnet user-secrets set "ConnectionStrings:Postgres" "Host=localhost;Port=5433;Database=tasktracker;Username=tasktracker;Password=<пароль из .env>"
dotnet ef database update
```

**3. API.** Запуск из корня решения: http://localhost:5180, Swagger UI на `/swagger`.

```bash
dotnet run --project TaskTracker --launch-profile http
```

**4. Фронтенд.** Откройте http://localhost:5173. Vite проксирует `/api` на бэкенд, CORS не нужен.

```bash
cd frontend
npm install
npm run dev
```

**Тесты:**

```bash
dotnet test
```
