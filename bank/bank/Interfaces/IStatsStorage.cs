namespace GuessNumberGame.Interfaces;

public interface IStatsStorage
{
    void Save(GameStatRecord record);
    List<GameStatRecord> GetAll();
}
