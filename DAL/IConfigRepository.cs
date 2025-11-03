using Domain;

namespace DAL;

public interface IConfigRepository
{
    List<string> GetConfigurationNames();
    GameConfig GetConfigurationByName(string name);
    void CreateNewGameConfig(GameConfig newConfig);

    bool DoesConfNameExist(string name);
}