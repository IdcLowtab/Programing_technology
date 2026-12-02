using GuessNumberGame.Interfaces;

namespace GuessNumberGame;

public class EasyLevel : IDifficulty
{
    public string Title => "Легкий (от 1 до 50)";
    public GameConfig CreateConfig() => new() { LevelName = "Легкий", Min = 1, Max = 50 };
}

public class NormalLevel : IDifficulty
{
    public string Title => "Средний (от 1 до 100)";
    public GameConfig CreateConfig() => new() { LevelName = "Средний", Min = 1, Max = 100 };
}

public class HardLevel : IDifficulty
{
    public string Title => "Сложный (от 1 до 500)";
    public GameConfig CreateConfig() => new() { LevelName = "Сложный", Min = 1, Max = 500 };
}

public class CustomLevel : IDifficulty
{
    private readonly IInput _input;
    public CustomLevel(IInput input) => _input = input;
    public string Title => "Свои настройки";

    public GameConfig CreateConfig()
    {
        int min = _input.ReadNumber("Введи минимальное число: ", -100000, 100000);
        int max = _input.ReadNumber($"Введи максимальное число (больше {min}): ", min + 1, 1000000);
        return new GameConfig { LevelName = $"Свой ({min}..{max})", Min = min, Max = max };
    }
}