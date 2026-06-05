import { useState } from 'react'

interface Props {
  onStart: (debateId: string, topic: string) => void
}

const SUGGESTIONS = [
  'AI will replace most jobs within 10 years',
  'Remote work is better than office work',
  'Social media does more harm than good',
  'Nuclear energy is the best solution to climate change',
]

export default function SetupPage({ onStart }: Props) {
  const [topic, setTopic] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    if (!topic.trim()) return
    setLoading(true)
    setError('')
    try {
      const res = await fetch('/api/debate', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ topic }),
      })
      if (!res.ok) throw new Error('Failed to create debate')
      const { debateId } = await res.json()
      onStart(debateId, topic)
    } catch {
      setError('Failed to start debate. Please try again.')
      setLoading(false)
    }
  }

  return (
    <div className="max-w-xl mx-auto px-4 py-16">
      <h1 className="text-3xl font-bold text-white mb-2">Start a Debate</h1>
      <p className="text-slate-400 mb-8">
        Two AIs argue for and against your topic. A third judges each round.
      </p>

      <form onSubmit={handleSubmit} className="space-y-4">
        <textarea
          className="w-full bg-slate-800 border border-slate-700 rounded-lg px-4 py-3 text-white placeholder-slate-500 focus:outline-none focus:border-indigo-500 resize-none"
          rows={3}
          placeholder="Enter a debate topic..."
          value={topic}
          onChange={e => setTopic(e.target.value)}
          disabled={loading}
        />
        {error && <p className="text-red-400 text-sm">{error}</p>}
        <button
          type="submit"
          disabled={!topic.trim() || loading}
          className="w-full bg-indigo-600 hover:bg-indigo-500 disabled:opacity-40 text-white font-semibold py-3 rounded-lg transition-colors"
        >
          {loading ? 'Creating...' : 'Start Debate'}
        </button>
      </form>

      <div className="mt-8">
        <p className="text-xs text-slate-500 mb-3 uppercase tracking-wider">Try one of these</p>
        <div className="space-y-2">
          {SUGGESTIONS.map(s => (
            <button
              key={s}
              onClick={() => setTopic(s)}
              className="block w-full text-left text-sm text-slate-400 hover:text-white bg-slate-800/50 hover:bg-slate-800 px-4 py-2.5 rounded-lg transition-colors"
            >
              {s}
            </button>
          ))}
        </div>
      </div>
    </div>
  )
}
