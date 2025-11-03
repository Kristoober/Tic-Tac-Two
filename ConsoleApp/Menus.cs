using DAL;
using MenuSystem;

namespace ConsoleApp;

public static class Menus
{
    
    private static IConfigRepository _configRepository = default!;
    private static IGameRepository _gameRepository = default!;

    public static void Init(IConfigRepository configRepository, IGameRepository gameRepository)
    {
        _configRepository = configRepository;
        _gameRepository = gameRepository;
    }

    /*public static readonly Menu GamemodeMenu = new Menu(
        EMenuLevel.Secondary,
        "CHOOSE GAMEMODE",
        [
            new MenuItem()
            {
                Shortcut = "1",
                Title = "Player v Player",
                MenuItemAction = () => GameController.NewLoop(_configRepository, _gameRepository)
            },
            new MenuItem()
            {
                Shortcut = "2",
                Title = "Player v AI",
                MenuItemAction = () => GameController
            },
                new MenuItem()
            {
                Shortcut = "3",
                Title = "AI v AI",
                MenuItemAction = 
            },
        ]);*/

    public static readonly Menu MainMenu = new Menu(
        EMenuLevel.Main,
        "TIC-TAC-TWO",
        [
            new MenuItem()
            {
                Shortcut = "N",
                Title = "New Game",
                MenuItemAction = () => GameController.NewLoop(_configRepository, _gameRepository)
            },
            new MenuItem()
            {
                Shortcut = "L",
                Title = "Load game",
                MenuItemAction = () => GameController.LoadLoop(_configRepository, _gameRepository)
            },
            new MenuItem()
            {
                Shortcut = "C",
                Title = "Create New Configuration", 
                MenuItemAction = () => ConfigController.MainLoop(_configRepository)
            },
        ]);
}