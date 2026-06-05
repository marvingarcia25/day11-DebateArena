using DebateArena.Services;
using Xunit;

public class DebateStoreTests
{
    [Fact]
    public void Create_ReturnsEightCharId()
    {
        var store = new DebateStore();
        var id = store.Create("AI is good");
        Assert.Equal(8, id.Length);
    }

    [Fact]
    public void Get_ReturnsStateWithCorrectTopic()
    {
        var store = new DebateStore();
        var id = store.Create("AI is good");
        Assert.Equal("AI is good", store.Get(id)!.Topic);
    }

    [Fact]
    public void AddRound_AccumulatesScores()
    {
        var store = new DebateStore();
        var id = store.Create("topic");
        store.AddRound(id, new Round("p", "o", "j", 8, 5));
        var state = store.Get(id)!;
        Assert.Equal(8, state.CumulativeProponent);
        Assert.Equal(5, state.CumulativeOpponent);
        Assert.Null(state.Winner);
    }

    [Fact]
    public void AddRound_NoWinnerAfterOneRoundEvenWithLargeLead()
    {
        var store = new DebateStore();
        var id = store.Create("topic");
        store.AddRound(id, new Round("p", "o", "j", 10, 1));
        Assert.Null(store.Get(id)!.Winner);
    }

    [Fact]
    public void AddRound_DeclaresProponentWinnerAfterRound2WithThreePlusLead()
    {
        var store = new DebateStore();
        var id = store.Create("topic");
        store.AddRound(id, new Round("p", "o", "j", 8, 5));
        store.AddRound(id, new Round("p", "o", "j", 8, 5));
        Assert.Equal("Proponent", store.Get(id)!.Winner);
    }

    [Fact]
    public void AddRound_DeclaresOpponentWinnerAfterRound2WithThreePlusLead()
    {
        var store = new DebateStore();
        var id = store.Create("topic");
        store.AddRound(id, new Round("p", "o", "j", 4, 8));
        store.AddRound(id, new Round("p", "o", "j", 4, 8));
        Assert.Equal("Opponent", store.Get(id)!.Winner);
    }

    [Fact]
    public void AddRound_NoWinnerWhenLeadIsLessThanThreeAfterRound2()
    {
        var store = new DebateStore();
        var id = store.Create("topic");
        store.AddRound(id, new Round("p", "o", "j", 7, 6));
        store.AddRound(id, new Round("p", "o", "j", 7, 6));
        Assert.Null(store.Get(id)!.Winner);
    }

    [Fact]
    public void AddRound_WinnerDoesNotChangeAfterDeclared()
    {
        var store = new DebateStore();
        var id = store.Create("topic");
        store.AddRound(id, new Round("p", "o", "j", 8, 5));
        store.AddRound(id, new Round("p", "o", "j", 8, 5)); // winner declared: Proponent
        store.AddRound(id, new Round("p", "o", "j", 0, 10)); // opponent gains but winner unchanged
        Assert.Equal("Proponent", store.Get(id)!.Winner);
    }

    [Fact]
    public void AddRound_ThrowsKeyNotFoundForInvalidId()
    {
        var store = new DebateStore();
        Assert.Throws<KeyNotFoundException>(() =>
            store.AddRound("invalid", new Round("p", "o", "j", 1, 1)));
    }
}
