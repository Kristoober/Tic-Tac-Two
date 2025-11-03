using Domain;

namespace DAL;

public class ConfigRepositoryHardcoded: IConfigRepository
{
    private List<GameConfig> _gameConfigs = new List<GameConfig>()
    {
        new GameConfig()
        {
            Name = "Classical"
        },
        new GameConfig()
        {
            Name = "Big board",
            BoardSizeWidth = 10,
            BoardSizeHeight = 10,
            NoOfOPieces = 8,
            NoOfXPieces = 8,
            WinCondition = 4,
            MovePieceAfterNMoves = 3,
        },
    };

    public List<string> GetConfigurationNames()
    {
        return _gameConfigs
            .OrderBy(x => x.Name)
            .Select(config => config.Name)
            .ToList();
    }

    public GameConfig GetConfigurationByName(string name)
    {
        return _gameConfigs.Single(c => c.Name == name);
    }

    public void CreateNewGameConfig(GameConfig newConfig)
    {
        throw new NotImplementedException();
    }

    public bool DoesConfNameExist(string name)
    {
        throw new NotImplementedException();
    }
}