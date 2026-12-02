using GuessNumberGame.Interfaces;

namespace GuessNumberGame;

public class DefaultRandomGenerator : INumberGenerator
{
    private readonly Random _random = new();
    public int Next(int min, int max) => _random.Next(min, max + 1);
}

public class ConsoleService : IInput, IOutput
{
    public void Print(string text) => Console.WriteLine(text);

    public int ReadNumber(string message, int min, int max)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out int number) && number >= min && number <= max)
                return number;

            Console.WriteLine($"Ошибка! Нужно целое число от {min} до {max}.");
        }
    }
}