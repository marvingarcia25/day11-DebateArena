import { useState } from 'react'
import SetupPage from './components/SetupPage'
import DebatePage from './components/DebatePage'

type View = 'setup' | 'debate'

export default function App() {
  const [view, setView] = useState<View>('setup')
  const [debateId, setDebateId] = useState('')
  const [topic, setTopic] = useState('')

  function handleStart(id: string, t: string) {
    setDebateId(id)
    setTopic(t)
    setView('debate')
  }

  function handleReset() {
    setDebateId('')
    setTopic('')
    setView('setup')
  }

  return (
    <div className="min-h-dvh flex flex-col bg-slate-950 text-slate-100">
      <header className="border-b border-slate-800 px-6 h-12 flex items-center justify-between">
        <span className="font-bold tracking-tight">
          Debate<span className="text-indigo-400">Arena</span>
        </span>
        {view === 'debate' && (
          <button onClick={handleReset} className="text-xs text-slate-400 hover:text-white transition-colors">
            New debate
          </button>
        )}
      </header>
      <main className="flex-1">
        {view === 'setup'
          ? <SetupPage onStart={handleStart} />
          : <DebatePage debateId={debateId} topic={topic} />
        }
      </main>
      <footer className="border-t border-slate-800 px-6 py-2 text-xs text-slate-600 flex justify-between">
        <span>Day 011 · 1000-day challenge</span>
        <span>Multi-agent · Claude · ASP.NET Core</span>
      </footer>
    </div>
  )
}
