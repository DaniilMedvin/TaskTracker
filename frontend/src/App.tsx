import { TasksPage } from './pages/TasksPage'

export default function App() {
  return (
    <>
      <div className="backdrop" aria-hidden>
        <span className="blob blob--teal" />
        <span className="blob blob--violet" />
        <span className="blob blob--orange" />
      </div>
      <TasksPage />
    </>
  )
}
