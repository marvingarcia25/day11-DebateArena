# day11_DebateArena — Multi-Agent Debate Arena

Give it a topic and watch two AI agents argue it out, round by round, with a judge keeping score.

Two Claude agents — a proponent and an opponent — debate a topic you choose. Each argument streams in live, token by token, over Server-Sent Events. A judge scores both sides each round, and a scoreboard tracks who's ahead until there's a winner.

## What it does

- Enter a topic; two agents debate it across rounds
- Live token streaming per argument (SSE)
- A judge scores each round; cumulative scoreboard and final winner
- Concurrency-guarded so rounds can't overlap

## Stack

- ASP.NET Core (minimal API, .NET 8)
- React + Vite + Tailwind (ClientApp builds into `wwwroot`)
- Anthropic Claude API (streaming)
- In-memory `DebateStore`; xUnit tests

## Running it

```
cd ClientApp && npm install && npm run build && cd ..
dotnet run
```

Set `Anthropic:ApiKey` in `appsettings.json` or user-secrets; without it the streamer returns a stub so the UI still runs.

## Tests

```
dotnet test
```

---

Day 11 of building a small thing every day.
