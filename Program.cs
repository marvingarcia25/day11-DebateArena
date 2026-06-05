using DebateArena.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();
builder.Services.AddSingleton<ClaudeStreamClient>();
builder.Services.AddSingleton<DebateStore>();
builder.Services.AddSingleton<DebateService>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// POST /api/debate — create debate, return id
app.MapPost("/api/debate", (CreateDebateRequest req, DebateStore store) =>
{
    if (string.IsNullOrWhiteSpace(req.Topic))
        return Results.BadRequest(new { error = "Topic is required." });
    var id = store.Create(req.Topic.Trim());
    return Results.Ok(new { debateId = id });
});

// GET /api/debate/{id} — current state (topic, scores, winner)
app.MapGet("/api/debate/{id}", (string id, DebateStore store) =>
{
    var state = store.Get(id);
    if (state is null) return Results.NotFound();
    return Results.Ok(new
    {
        topic = state.Topic,
        rounds = state.Rounds.Count,
        cumulativeProponent = state.CumulativeProponent,
        cumulativeOpponent = state.CumulativeOpponent,
        winner = state.Winner
    });
});

// GET /api/debate/{id}/round — SSE stream for the next round
app.MapGet("/api/debate/{id}/round", async (string id, HttpContext ctx, DebateStore store, DebateService svc) =>
{
    var state = store.Get(id);
    if (state is null) { ctx.Response.StatusCode = 404; return; }
    if (state.Winner is not null) { ctx.Response.StatusCode = 400; return; }
    if (!store.TryStartRound(id)) { ctx.Response.StatusCode = 409; return; }
    try { await svc.RunRoundAsync(id, ctx.Response, ctx.RequestAborted); }
    catch (OperationCanceledException) { }
    finally { store.FinishRound(id); }
});

app.MapFallbackToFile("index.html");
app.Run();

record CreateDebateRequest(string Topic);
