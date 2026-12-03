using GuessNumberGame;
using GuessNumberGame.Interfaces;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var console = new ConsoleService();
var generator = new DefaultRandomGenerator();
var statsStorage = new FileStatsStorage("stats.json");
var statsPrinter = new StatsPrinter(statsStorage, console);

var game = new GuessGame(generator, console);
new ConsoleGameWatcher(console).Attach(game);
new StatsGameWatcher(statsStorage).Attach(game);

var levels = new List<IDifficulty>
{
    new EasyLevel(),
    new NormalLevel(),
    new HardLevel(),
    new CustomLevel(console)
};

while (true)
{
    console.Print("=== ИГРА: УГАДАЙ ЧИСЛО ===");
    console.Print("1. Играть");
    console.Print("2. Посмотреть статистику");
    console.Print("0. Выход");

    int menuChoice = console.ReadNumber("Выбери пункт меню: ", 0, 2);

    if (menuChoice == 0)
        break;

    if (menuChoice == 2)
    {
        statsPrinter.PrintHistory();
        continue;
    }

    console.Print("\nВыбери уровень сложности:");
    for (int i = 0; i < levels.Count; i++)
    {
        console.Print($"{i + 1}. {levels[i].Title}");
    }

    int choice = console.ReadNumber("Твой выбор: ", 1, levels.Count) - 1;
    GameConfig config = levels[choice].CreateConfig();

    game.Start(config);
}