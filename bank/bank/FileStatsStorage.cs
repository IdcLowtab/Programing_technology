using System.Text.Json;
using GuessNumberGame.Interfaces;

namespace GuessNumberGame;

public class FileStatsStorage : IStatsStorage
{
    private readonly string _filePath;

    public FileStatsStorage(string filePath = "stats.json")
    {
        _filePath = filePath;
    }

    public void Save(GameStatRecord record)
    {
        var records = GetAll();
        records.Add(record);

        string json = JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_filePath, json);
    }

    public List<GameStatRecord> GetAll()
    {
        if (!File.Exists(_filePath))
            return new List<GameStatRecord>();

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<GameStatRecord>>(json) ?? new List<GameStatRecord>();
        }
        catch
        {
            // Если файл статистики случайно повредился, не падаем с ошибкой
            return new List<GameStatRecord>();
        }
    }
}