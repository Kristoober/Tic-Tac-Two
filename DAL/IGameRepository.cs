using Domain;

namespace DAL;

public interface IGameRepository
{
    public void SaveGame(string jsonStateString, string gameConfigName, string xPass, string oPass);

    public List<string> GetSaveNames();

    public GameState LoadGame(string name);

    public string GetSaveConfigName(string fileName);

    public string GetSaveNameFromPasswords(string oPass, string xPass, string configName);
}