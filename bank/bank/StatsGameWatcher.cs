using GuessNumberGame.Interfaces;

namespace GuessNumberGame;

public class StatsGameWatcher
{
    private readonly IStatsStorage _storage;

    public StatsGameWatcher(IStatsStorage storage)
    {
        _storage = storage;
    }

    public void Attach(GuessGame game)
    {
        game.OnGameOver += (sender, args) =>
        {
            var record = new GameStatRecord
            {
                Date = DateTime.Now,
                LevelName = args.LevelName,
                SecretNumber = args.SecretNumber,
                Attempts = args.TotalAttempts
            };

            _storage.Save(record);
        };
    }
}