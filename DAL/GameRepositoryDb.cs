using System.Text.RegularExpressions;
using Domain;

namespace DAL;

public class GameRepositoryDb : IGameRepository
{
    private readonly AppDbContext _context;

    public GameRepositoryDb(AppDbContext context)
    {
        _context = context;
    }
    public void SaveGame(string jsonStateString, string gameConfigName, string xPass, string oPass)
    {
        var matchingSaves = _context.SaveGames
            .Where(g => g.XPassword == xPass && g.OPassword == oPass)
            .ToList();

        foreach (var save in matchingSaves)
        {

            var existingConfigName = GetSaveConfigName(save.GamestateName);
            if (existingConfigName == gameConfigName)
            {
                save.SerializedJsonString = jsonStateString;
                _context.SaveChanges();
                return;
            }
        }

        var gameState = new GameStateEntity
            {
                GamestateName = gameConfigName + " " + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fffffffzz"),
                XPassword = xPass,
                OPassword = oPass,
                SerializedJsonString = jsonStateString,
            };

        _context.SaveGames.Add(gameState);
        _context.SaveChanges();
    }

    public List<string> GetSaveNames()
    {
        return _context.SaveGames.Select(s => s.GamestateName.ToString()).ToList();
    }

    public GameState LoadGame(string name)
    {
        var gameState = _context.SaveGames.FirstOrDefault(s => s.GamestateName == name);

        GameState loadedGame = System.Text.Json.JsonSerializer.Deserialize<GameState>(gameState!.SerializedJsonString)!;

        return loadedGame;
    }
    
    public string GetSaveConfigName(string fileName)
    {
        var gameState = _context.SaveGames.FirstOrDefault(s => s.GamestateName == fileName);
        
        string pattern = @"(.*?) \d{4}-\d{2}-\d{2}-\d{2}-\d{2}-\d{2}-\d{7}\+\d{2}";
        
        var match = Regex.Match(gameState!.GamestateName, pattern);
    
        if (!match.Success)
        {
            throw new ArgumentException("Invalid filename format");
        }
        
        return match.Groups[1].Value;
    }

    public string GetSaveNameFromPasswords(string oPass, string xPass, string configName)
    {
        var matchingSaves = _context.SaveGames
            .Where(g => g.XPassword == xPass && g.OPassword == oPass)
            .ToList();

        foreach (var save in matchingSaves)
        {

            var existingConfigName = GetSaveConfigName(save.GamestateName);
            if (existingConfigName == configName)
            {
                return save.GamestateName;
            }
        }

        return "";
    }
}