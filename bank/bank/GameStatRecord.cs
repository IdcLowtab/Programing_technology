namespace GuessNumberGame;

public class GameStatRecord
{
    public DateTime Date { get; set; }
    public string LevelName { get; set; } = "";
    public int SecretNumber { get; set; }
    public int Attempts { get; set; }
}
