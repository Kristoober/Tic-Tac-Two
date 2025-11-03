

using Domain;

namespace DAL;

public class ConfigRepositoryJson : IConfigRepository
{
    public List<string> GetConfigurationNames()
    {
        CheckAndCreateInitialConfig();

        return Directory
            .GetFiles(FileHelper.BasePath, "*" + FileHelper.ConfigExtension)
            .Select(fullFileName =>
                Path.GetFileNameWithoutExtension(
                    Path.GetFileNameWithoutExtension(fullFileName)
                )
            )
            .ToList();
    }

    public GameConfig GetConfigurationByName(string name)
    {
        var configJsonStr = File.ReadAllText(FileHelper.BasePath + name + FileHelper.ConfigExtension);
        var config = System.Text.Json.JsonSerializer.Deserialize<GameConfig>(configJsonStr);
        return config!;

    }

    private void CheckAndCreateInitialConfig()
    {
        if (Directory.Exists(FileHelper.BasePath))
        {
            Directory.CreateDirectory(FileHelper.BasePath);
        }

        var data = Directory.GetFiles(FileHelper.BasePath, "*" + FileHelper.ConfigExtension).ToList();
        if (data.Count == 0)
        {
            var hardcodedRepo = new ConfigRepositoryHardcoded();
            var optionNames = hardcodedRepo.GetConfigurationNames();
            foreach (var optionName in optionNames)
            {
                var gameOption = hardcodedRepo.GetConfigurationByName(optionName);
                var optionJsonStr = System.Text.Json.JsonSerializer.Serialize(gameOption);
                File.WriteAllText(FileHelper.BasePath + gameOption.Name + FileHelper.ConfigExtension, optionJsonStr);
            }
        }
    }

    public void CreateNewGameConfig(GameConfig newConfig)
    {
        var filePath = Path.Combine(FileHelper.BasePath + newConfig.Name + FileHelper.ConfigExtension);

        var configJsonString = System.Text.Json.JsonSerializer.Serialize(newConfig);
        File.WriteAllText(filePath, configJsonString);
        Console.WriteLine($"New configuration {newConfig.Name} has been created");
    }

    public bool DoesConfNameExist(string name)
    {
        return File.Exists(FileHelper.BasePath + name + FileHelper.ConfigExtension);
    }
}