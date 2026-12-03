using GuessNumberGame.Interfaces;

namespace GuessNumberGame;

public class StatsPrinter
{
    private readonly IStatsStorage _storage;
    private readonly IOutput _output;

    public StatsPrinter(IStatsStorage storage, IOutput output)
    {
        _storage = storage;
        _output = output;
    }

    public void PrintHistory()
    {
        var history = _storage.GetAll();
        _output.Print("\n--- СТАТИСТИКА ИГР ---");

        if (history.Count == 0)
        {
            _output.Print("Пока не сыграно ни одной игры.\n");
            return;
        }

        double avgAttempts = history.Average(x => x.Attempts);
        _output.Print($"Всего сыграно игр: {history.Count} | Среднее число попыток: {avgAttempts:F1}\n");

        foreach (var item in history)
        {
            _output.Print($"[{item.Date:dd.MM.yyyy HH:mm}] {item.LevelName} — число {item.SecretNumber}, попыток: {item.Attempts}");
        }
        _output.Print("");
    }
}