using Domain;

namespace DAL;

public class ConfigRepositoryDb : IConfigRepository
{
    private readonly AppDbContext _context;

    public ConfigRepositoryDb(AppDbContext context)
    {
        _context = context;
    }

    public List<string> GetConfigurationNames()
    {
        CheckAndCreateInitialConfig();
        
        return _context.Configurations.Select(s => s.ConfigName.ToString()).ToList();
    }
    
    private void CheckAndCreateInitialConfig()
    {
        // Check if there are any existing configurations in the database
        if (!_context.Configurations.Any())
        {
            var hardcodedRepo = new ConfigRepositoryHardcoded();
            var optionNames = hardcodedRepo.GetConfigurationNames();

            foreach (var optionName in optionNames)
            {
                var gameOption = hardcodedRepo.GetConfigurationByName(optionName);

                // Create a new ConfigEntity for each configuration
                var config = new ConfigEntity
                {
                    Id = gameOption.Id,
                    ConfigName = gameOption.Name,
                    BoardSizeWidth = gameOption.BoardSizeWidth,
                    BoardSizeHeight = gameOption.BoardSizeHeight,
                    NoOfOPieces = gameOption.NoOfOPieces,
                    NoOfXPieces = gameOption.NoOfXPieces,
                    WinCondition = gameOption.WinCondition,
                    MovePieceAfterNMoves = gameOption.MovePieceAfterNMoves
                    //SerializedJsonString = System.Text.Json.JsonSerializer.Serialize(gameOption)
                };

                _context.Configurations.Add(config);
            }
        
            // Save all configurations to the database
            _context.SaveChanges();
        }
    }

    public GameConfig GetConfigurationByName(string name)
    {
        var gameConfig = _context.Configurations.FirstOrDefault(s => s.ConfigName == name);

        /*GameConfig loadedConfig =
            System.Text.Json.JsonSerializer.Deserialize<GameConfig>(gameConfig!.SerializedJsonString)!;*/
        
        var loadedConfig = new GameConfig
        {
            Id = gameConfig!.Id,
            Name = gameConfig.ConfigName,
            BoardSizeWidth = gameConfig.BoardSizeWidth,
            BoardSizeHeight = gameConfig.BoardSizeHeight,
            NoOfOPieces = gameConfig.NoOfOPieces,
            NoOfXPieces = gameConfig.NoOfXPieces,
            WinCondition = gameConfig.WinCondition,
            MovePieceAfterNMoves = gameConfig.MovePieceAfterNMoves
        };

        return loadedConfig;
    }

    public void CreateNewGameConfig(GameConfig newConfig)
    {
        var existingConfig = _context.Configurations.FirstOrDefault(c => c.ConfigName == newConfig.Name);

        if (existingConfig != null)
        {
            existingConfig.BoardSizeWidth = newConfig.BoardSizeWidth;
            existingConfig.BoardSizeHeight = newConfig.BoardSizeHeight;
            existingConfig.NoOfOPieces = newConfig.NoOfOPieces;
            existingConfig.NoOfXPieces = newConfig.NoOfXPieces;
            existingConfig.WinCondition = newConfig.WinCondition;
            existingConfig.MovePieceAfterNMoves = newConfig.MovePieceAfterNMoves;
        }
        else
        {
            var config = new ConfigEntity()
            {
                Id = newConfig.Id,
                ConfigName = newConfig.Name,
                BoardSizeWidth = newConfig.BoardSizeWidth,
                BoardSizeHeight = newConfig.BoardSizeHeight,
                NoOfOPieces = newConfig.NoOfOPieces,
                NoOfXPieces = newConfig.NoOfXPieces,
                WinCondition = newConfig.WinCondition,
                MovePieceAfterNMoves = newConfig.MovePieceAfterNMoves
            };

            _context.Configurations.Add(config);
        }
        _context.SaveChanges();
    }

    public bool DoesConfNameExist(string name)
    {
        return _context.Configurations.Any(config => config.ConfigName == name);
    }
}