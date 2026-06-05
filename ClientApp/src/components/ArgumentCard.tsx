interface Props {
  side: 'proponent' | 'opponent'
  text: string
  isActive: boolean
}

const CONFIG = {
  proponent: {
    label: 'Proponent',
    sub: 'Arguing FOR',
    border: 'border-indigo-500/60',
    dot: 'bg-indigo-400',
    name: 'text-indigo-400',
  },
  opponent: {
    label: 'Opponent',
    sub: 'Arguing AGAINST',
    border: 'border-rose-500/60',
    dot: 'bg-rose-400',
    name: 'text-rose-400',
  },
}

export default function ArgumentCard({ side, text, isActive }: Props) {
  const c = CONFIG[side]
  return (
    <div className={`bg-slate-900 border rounded-xl p-5 flex flex-col gap-3 transition-colors ${isActive ? c.border : 'border-slate-800'}`}>
      <div className="flex items-center gap-2">
        <span className={`w-2 h-2 rounded-full flex-shrink-0 ${isActive ? c.dot + ' animate-pulse' : 'bg-slate-700'}`} />
        <span className={`text-sm font-semibold ${c.name}`}>{c.label}</span>
        <span className="text-xs text-slate-500">{c.sub}</span>
      </div>
      <p className="text-slate-300 text-sm leading-relaxed min-h-[80px] whitespace-pre-wrap">
        {text || <span className="text-slate-600 italic">Waiting...</span>}
      </p>
    </div>
  )
}
