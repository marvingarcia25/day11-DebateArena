interface Props {
  text: string
  isActive: boolean
  roundScore: { roundProponent: number; roundOpponent: number } | null
}

export default function JudgePanel({ text, isActive, roundScore }: Props) {
  const displayText = text.replace(/SCORES:\s*\{[^}]+\}/, '').trim()

  return (
    <div className={`bg-slate-900 border rounded-xl p-5 transition-colors ${isActive ? 'border-amber-500/60' : 'border-slate-800'}`}>
      <div className="flex items-center gap-2 mb-3">
        <span className={`w-2 h-2 rounded-full flex-shrink-0 ${isActive ? 'bg-amber-400 animate-pulse' : 'bg-slate-700'}`} />
        <span className="text-sm font-semibold text-amber-400">Judge</span>
        <span className="text-xs text-slate-500">Impartial evaluator</span>
      </div>
      <p className="text-slate-300 text-sm leading-relaxed min-h-[56px] whitespace-pre-wrap">
        {displayText || <span className="text-slate-600 italic">Waiting for arguments...</span>}
      </p>
      {roundScore && (
        <div className="mt-3 pt-3 border-t border-slate-800 flex gap-6 text-sm">
          <span className="text-slate-500">
            Proponent <span className="text-indigo-400 font-bold">{roundScore.roundProponent}/10</span>
          </span>
          <span className="text-slate-500">
            Opponent <span className="text-rose-400 font-bold">{roundScore.roundOpponent}/10</span>
          </span>
        </div>
      )}
    </div>
  )
}
