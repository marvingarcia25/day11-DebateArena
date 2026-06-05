using System.Collections.Concurrent;

namespace DebateArena.Services;

public record Round(
    string ProponentArg,
    string OpponentArg,
    string JudgeVerdict,
    int ProponentScore,
    int OpponentScore
);

public class DebateState
{
    public required string Topic { get; init; }
    public List<Round> Rounds { get; } = [];
    public int CumulativeProponent { get; set; }
    public int CumulativeOpponent { get; set; }
    public string? Winner { get; set; }
    public bool IsRoundRunning { get; set; }
}

public class DebateStore
{
    private readonly ConcurrentDictionary<string, DebateState> _debates = new();

    public string Create(string topic)
    {
        var id = Guid.NewGuid().ToString("N")[..8];
        _debates[id] = new DebateState { Topic = topic };
        return id;
    }

    public DebateState? Get(string id) =>
        _debates.TryGetValue(id, out var d) ? d : null;

    public bool TryStartRound(string id)
    {
        var state = Get(id);
        if (state is null) return false;
        lock (state)
        {
            if (state.IsRoundRunning) return false;
            state.IsRoundRunning = true;
            return true;
        }
    }

    public void FinishRound(string id)
    {
        var state = Get(id);
        if (state is null) return;
        lock (state)
        {
            state.IsRoundRunning = false;
        }
    }

    public void AddRound(string id, Round round)
    {
        var state = Get(id) ?? throw new KeyNotFoundException($"Debate {id} not found");
        lock (state)
        {
            state.Rounds.Add(round);
            state.CumulativeProponent += round.ProponentScore;
            state.CumulativeOpponent += round.OpponentScore;

            if (state.Rounds.Count >= 2 && state.Winner is null)
            {
                var diff = state.CumulativeProponent - state.CumulativeOpponent;
                if (Math.Abs(diff) >= 3)
                    state.Winner = diff > 0 ? "Proponent" : "Opponent";
            }
        }
    }
}
