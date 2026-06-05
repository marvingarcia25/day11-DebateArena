using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DebateArena.Services;

public partial class DebateService
{
    private readonly ClaudeStreamClient _claude;
    private readonly DebateStore _store;

    private const string ProponentSystem = """
        You are a confident debate champion arguing STRONGLY IN FAVOR of the given topic.
        Be persuasive and direct. Write exactly 2-3 sentences. No more.
        Do not hedge or acknowledge the other side.
        """;

    private const string OpponentSystem = """
        You are a sharp debate champion arguing STRONGLY AGAINST the given topic.
        Directly counter the Proponent's argument. Write exactly 2-3 sentences. No more.
        Do not hedge or concede points.
        """;

    private const string JudgeSystem = """
        You are an impartial debate judge. Evaluate the round in 2-3 sentences of reasoning.
        Then on a new line output EXACTLY this (replace N with integer scores 1-10, nothing else after):
        SCORES: {"proponent": N, "opponent": N}
        Base scores on logic, evidence, and persuasiveness.
        """;

    public DebateService(ClaudeStreamClient claude, DebateStore store)
    {
        _claude = claude;
        _store = store;
    }

    public async Task RunRoundAsync(string debateId, HttpResponse response, CancellationToken ct = default)
    {
        var state = _store.Get(debateId) ?? throw new KeyNotFoundException($"Debate {debateId} not found");

        response.Headers["Content-Type"] = "text/event-stream";
        response.Headers["Cache-Control"] = "no-cache";
        response.Headers["X-Accel-Buffering"] = "no";

        var lastOpponentArg = state.Rounds.LastOrDefault()?.OpponentArg;
        var roundNum = state.Rounds.Count + 1;

        var proponentArg = new StringBuilder();
        var opponentArg = new StringBuilder();
        var judgeText = new StringBuilder();

        try
        {
            // --- Proponent ---
            var proponentPrompt = roundNum == 1
                ? $"Topic: {state.Topic}\n\nMake your opening argument."
                : $"Topic: {state.Topic}\n\nOpponent's last argument: {lastOpponentArg}\n\nRespond and reinforce your position.";

            await foreach (var token in _claude.StreamAsync(ProponentSystem,
                [new { role = "user", content = proponentPrompt }], ct))
            {
                proponentArg.Append(token);
                await WriteSseAsync(response, "proponent", token, ct);
            }
            await WriteSseAsync(response, "proponent_done", "", ct);

            // --- Opponent ---
            var opponentPrompt = $"Topic: {state.Topic}\n\nProponent just argued:\n{proponentArg}\n\nRefute this and argue against.";
            await foreach (var token in _claude.StreamAsync(OpponentSystem,
                [new { role = "user", content = opponentPrompt }], ct))
            {
                opponentArg.Append(token);
                await WriteSseAsync(response, "opponent", token, ct);
            }
            await WriteSseAsync(response, "opponent_done", "", ct);

            // --- Judge ---
            var judgePrompt = $"Topic: {state.Topic}\n\nProponent:\n{proponentArg}\n\nOpponent:\n{opponentArg}\n\nScore this round.";
            await foreach (var token in _claude.StreamAsync(JudgeSystem,
                [new { role = "user", content = judgePrompt }], ct))
            {
                judgeText.Append(token);
                await WriteSseAsync(response, "judge", token, ct);
            }
            await WriteSseAsync(response, "judge_done", "", ct);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            await WriteSseAsync(response, "error", ex.Message, ct);
            return;
        }

        // Parse scores and persist
        var (pScore, oScore) = ParseScores(judgeText.ToString());
        _store.AddRound(debateId, new Round(
            proponentArg.ToString(), opponentArg.ToString(), judgeText.ToString(), pScore, oScore));

        var updated = _store.Get(debateId)!;
        var payload = JsonSerializer.Serialize(new
        {
            roundProponent = pScore,
            roundOpponent = oScore,
            cumulativeProponent = updated.CumulativeProponent,
            cumulativeOpponent = updated.CumulativeOpponent,
            roundNumber = updated.Rounds.Count,
            winner = updated.Winner
        });
        await WriteSseAsync(response, "round_complete", payload, ct);
    }

    private static async Task WriteSseAsync(HttpResponse res, string evt, string data, CancellationToken ct)
    {
        var lines = data.Replace("\r\n", "\n").Split('\n');
        var framed = string.Join("\ndata: ", lines);
        await res.WriteAsync($"event: {evt}\ndata: {framed}\n\n", ct);
        await res.Body.FlushAsync(ct);
    }

    [GeneratedRegex(@"SCORES:\s*\{""proponent""\s*:\s*(\d+)\s*,\s*""opponent""\s*:\s*(\d+)\s*\}")]
    private static partial Regex ScoresRegex();

    private static (int pro, int opp) ParseScores(string text)
    {
        var m = ScoresRegex().Match(text);
        return m.Success ? (int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value)) : (5, 5);
    }
}
