import { useState, useCallback, useEffect, useRef } from 'react'
import ArgumentCard from './ArgumentCard'
import JudgePanel from './JudgePanel'
import ScoreBoard from './ScoreBoard'

interface Props {
  debateId: string
  topic: string
}

type Phase = 'idle' | 'proponent' | 'opponent' | 'judge' | 'complete' | 'error'

interface RoundResult {
  roundProponent: number
  roundOpponent: number
  cumulativeProponent: number
  cumulativeOpponent: number
  roundNumber: number
  winner: string | null
}

export default function DebatePage({ debateId, topic }: Props) {
  const [phase, setPhase] = useState<Phase>('idle')
  const [proponentText, setProponentText] = useState('')
  const [opponentText, setOpponentText] = useState('')
  const [judgeText, setJudgeText] = useState('')
  const [roundScore, setRoundScore] = useState<{ roundProponent: number; roundOpponent: number } | null>(null)
  const [totals, setTotals] = useState<RoundResult>({
    roundProponent: 0, roundOpponent: 0,
    cumulativeProponent: 0, cumulativeOpponent: 0,
    roundNumber: 0, winner: null,
  })
  const [error, setError] = useState('')
  const esRef = useRef<EventSource | null>(null)

  const startRound = useCallback(() => {
    // close any previous stream
    if (esRef.current) {
      esRef.current.close()
      esRef.current = null
    }

    setPhase('proponent')
    setProponentText('')
    setOpponentText('')
    setJudgeText('')
    setRoundScore(null)
    setError('')

    let closed = false
    const es = new EventSource(`/api/debate/${debateId}/round`)
    esRef.current = es

    es.addEventListener('proponent', (e) => setProponentText(p => p + e.data))
    es.addEventListener('proponent_done', () => setPhase('opponent'))
    es.addEventListener('opponent', (e) => setOpponentText(p => p + e.data))
    es.addEventListener('opponent_done', () => setPhase('judge'))
    es.addEventListener('judge', (e) => setJudgeText(p => p + e.data))
    es.addEventListener('round_complete', (e) => {
      try {
        const data: RoundResult = JSON.parse(e.data)
        setTotals(data)
        setRoundScore({ roundProponent: data.roundProponent, roundOpponent: data.roundOpponent })
      } catch {
        setError('Failed to parse round result.')
      }
      setPhase('complete')
      closed = true
      esRef.current = null
      es.close()
    })

    // Server-sent named 'error' event (has .data)
    es.addEventListener('error', (e) => {
      const msg = (e as MessageEvent).data as string
      setError(msg || 'An error occurred. Please try again.')
      setPhase('error')
      closed = true
      esRef.current = null
      es.close()
    })

    // Native transport error (no .data — network drop, 404, etc.)
    es.onerror = () => {
      if (closed) return
      closed = true
      esRef.current = null
      setError('Connection error. Please try again.')
      setPhase('error')
      es.close()
    }
  }, [debateId])

  useEffect(() => {
    return () => {
      if (esRef.current) {
        esRef.current.close()
        esRef.current = null
      }
    }
  }, [])

  const isStreaming = phase === 'proponent' || phase === 'opponent' || phase === 'judge'
  const isDone = totals.winner !== null

  return (
    <div className="max-w-4xl mx-auto px-4 py-6 space-y-4">
      <div className="text-center">
        <p className="text-slate-500 text-xs uppercase tracking-wider mb-1">Topic</p>
        <h2 className="text-xl font-semibold text-white">{topic}</h2>
      </div>

      <ScoreBoard
        cumulativeProponent={totals.cumulativeProponent}
        cumulativeOpponent={totals.cumulativeOpponent}
        roundNumber={totals.roundNumber}
        winner={totals.winner}
      />

      <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
        <ArgumentCard side="proponent" text={proponentText} isActive={phase === 'proponent'} />
        <ArgumentCard side="opponent" text={opponentText} isActive={phase === 'opponent'} />
      </div>

      <JudgePanel text={judgeText} isActive={phase === 'judge'} roundScore={roundScore} />

      {error && <p className="text-red-400 text-sm text-center">{error}</p>}

      <div className="flex justify-center pt-2">
        {isDone ? (
          <p className="text-slate-400 text-sm">
            Debate concluded after {totals.roundNumber} round{totals.roundNumber !== 1 ? 's' : ''}.
          </p>
        ) : (
          <button
            onClick={startRound}
            disabled={isStreaming}
            className="bg-indigo-600 hover:bg-indigo-500 disabled:opacity-40 text-white font-semibold px-8 py-3 rounded-lg transition-colors"
          >
            {phase === 'idle'
              ? 'Start Round 1'
              : isStreaming
              ? 'Round in progress...'
              : `Start Round ${totals.roundNumber + 1}`}
          </button>
        )}
      </div>
    </div>
  )
}
