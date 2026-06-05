interface Props {
  cumulativeProponent: number
  cumulativeOpponent: number
  roundNumber: number
  winner: string | null
}

export default function ScoreBoard({ cumulativeProponent, cumulativeOpponent, roundNumber, winner }: Props) {
  const max = Math.max(cumulativeProponent, cumulativeOpponent, 1)
  const proPct = (cumulativeProponent / max) * 100
  const oppPct = (cumulativeOpponent / max) * 100

  return (
    <div className="bg-slate-900 border border-slate-800 rounded-xl p-5">
      {winner && (
        <div className={`mb-4 text-center text-base font-bold ${winner === 'Proponent' ? 'text-indigo-400' : 'text-rose-400'}`}>
          {winner} wins the debate!
        </div>
      )}
      <div className="flex items-center justify-between text-xs text-slate-500 mb-3">
        <span>{roundNumber > 0 ? `After round ${roundNumber}` : 'No rounds yet'}</span>
        <span>Cumulative scores</span>
      </div>
      <div className="space-y-2.5">
        <div className="flex items-center gap-3">
          <span className="text-indigo-400 text-xs w-20">Proponent</span>
          <div className="flex-1 bg-slate-800 rounded-full h-2">
            <div className="bg-indigo-500 h-2 rounded-full transition-all duration-500" style={{ width: `${proPct}%` }} />
          </div>
          <span className="text-indigo-400 font-bold text-sm w-6 text-right">{cumulativeProponent}</span>
        </div>
        <div className="flex items-center gap-3">
          <span className="text-rose-400 text-xs w-20">Opponent</span>
          <div className="flex-1 bg-slate-800 rounded-full h-2">
            <div className="bg-rose-500 h-2 rounded-full transition-all duration-500" style={{ width: `${oppPct}%` }} />
          </div>
          <span className="text-rose-400 font-bold text-sm w-6 text-right">{cumulativeOpponent}</span>
        </div>
      </div>
    </div>
  )
}
