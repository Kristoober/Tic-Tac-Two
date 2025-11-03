using System.Text.RegularExpressions;
using Domain;

namespace DAL;

public class GameRepositoryJson : IGameRepository
{
    public void SaveGame(string jsonStateString, string gameConfigName, string xPass, string oPass)
    {
        var saveNames = GetSaveNames();
        
        foreach (var saveName in saveNames)
        {
            var gameState = LoadGame(saveName);
            
            if (gameState.XPassword == xPass && gameState.OPassword == oPass &&
                GetSaveConfigName(saveName) == gameConfigName)
            {
                var existingFileName = FileHelper.BasePath + saveName + FileHelper.GameExtension;
                File.WriteAllText(existingFileName, jsonStateString);
                return;
            }
        }
        
        var fileName = FileHelper.BasePath + 
                       gameConfigName + " " + 
                       DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fffffffzz") + 
                       FileHelper.GameExtension;
        
        File.WriteAllText(fileName, jsonStateString);
    }
    
    public List<string> GetSaveNames()
    {
        return Directory
            .GetFiles(FileHelper.BasePath, "*" + FileHelper.GameExtension)
            .Select(fullFileName =>
                Path.GetFileNameWithoutExtension(
                    Path.GetFileNameWithoutExtension(fullFileName)
                )
            )
            .ToList();
    }
    
    public GameState LoadGame(string name)
    {
        var gameStateJsonStr = File.ReadAllText(FileHelper.BasePath + name + FileHelper.GameExtension);
        var gState = System.Text.Json.JsonSerializer.Deserialize<GameState>(gameStateJsonStr);
        return gState!;

    }
    
    public string GetSaveConfigName(string fileName)
    {
        string pattern = @"(.*?) \d{4}-\d{2}-\d{2}-\d{2}-\d{2}-\d{2}-\d{7}\+\d{2}";
        
        var match = Regex.Match(fileName, pattern);
    
        if (!match.Success)
        {
            throw new ArgumentException("Invalid filename format");
        }
        
        return match.Groups[1].Value;
    }

    public string GetSaveNameFromPasswords(string oPass, string xPass, string configName)
    {
        var saveNames = GetSaveNames();
        
        foreach (var saveName in saveNames)
        {
            var gameState = LoadGame(saveName);
            
            if (gameState.XPassword == xPass && gameState.OPassword == oPass &&
                GetSaveConfigName(saveName) == configName)
            {
                return saveName;
            }
        }
        
        return "";
    }
}