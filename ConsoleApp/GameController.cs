using DAL;
using GameBrain;
using MenuSystem;
using Domain;

namespace ConsoleApp;

public class GameController
{
    private static IConfigRepository _configRepository = default!;
    private static IGameRepository _gameRepository = default!;

    private static bool _loadGameTag;
    
    public static string NewLoop(IConfigRepository configRepository, IGameRepository gameRepository)
    {
        _loadGameTag = false;
        _configRepository = configRepository;
        _gameRepository = gameRepository;
        
        Console.Clear();

        EGameMode chosenGameMode = ChooseGamemode();
        
        var chosenConfigShortcut = ChooseConfig();

        if (!int.TryParse(chosenConfigShortcut, out var configNo))
        {
            return chosenConfigShortcut;
        }

        var chosenConfig = _configRepository.GetConfigurationByName(
            _configRepository.GetConfigurationNames()[configNo]);
        
        var gameInstance = new TicTacTwoBrain(chosenConfig);

        gameInstance.SetGameMode(chosenGameMode);
        
        //initialize grid location on the board
        gameInstance.InitGrid();
        
        //main loop of gameplay
        return GameplayLoop(gameInstance);
    }

    public static string LoadLoop(IConfigRepository configRepository, IGameRepository gameRepository)
    {
        Console.Clear();

        _loadGameTag = true;
        _configRepository = configRepository;
        _gameRepository = gameRepository;
        
        var chosenSaveShortcut = ChooseSavedGame();

        if (!int.TryParse(chosenSaveShortcut, out var saveNo))
        {
            return chosenSaveShortcut;
        }

        var chosenSave = _gameRepository.LoadGame(
            _gameRepository.GetSaveNames()[saveNo]);

        var saveConfig = _gameRepository.GetSaveConfigName(_gameRepository.GetSaveNames()[saveNo]);

        var gameInstance = new TicTacTwoBrain(_configRepository.GetConfigurationByName(saveConfig));
        
        gameInstance.SetGameState(chosenSave);

        return GameplayLoop(gameInstance);

    }

    private static string GameplayLoop(TicTacTwoBrain gameInstance)
    {
        EGameMode gameMode = gameInstance.GetGameMode();
        switch (gameMode)
        {
            case EGameMode.Pvp:
                do
                {
                    if (PlayerInput(gameInstance) != "12345678")
                    {
                        break;
                    }
                } while (true);

                return "";
            
            case EGameMode.Pvpc:
                do
                {
                    if (PlayerInput(gameInstance) != "12345678")
                    {
                        break;
                    }

                    //ConsoleUI.Visualizer.DisplayBoard(gameInstance);
                    gameInstance.FindGrid(out var gridX, out var gridY);
                    if (CheckForWin(gameInstance, gridX, gridY))
                    {
                        break;
                    }
                    gameInstance.AiMove(gridX, gridY);
                } while (true);

                return "";
            
            case EGameMode.Pcvpc:
                do
                {
                    ConsoleUI.Visualizer.DisplayBoard(gameInstance);
                    gameInstance.FindGrid(out var gridX, out var gridY);
                    if (CheckForWin(gameInstance, gridX, gridY))
                    {
                        break;
                    }
                    gameInstance.AiMove(gridX, gridY);
                } while (true);
                
                return "";
        }

        return "";
    }

    private static string PlayerInput(TicTacTwoBrain gameInstance)
    {
        Console.Clear();
        
        //draws the boards current state for those amazing 4k visuals
        ConsoleUI.Visualizer.DisplayBoard(gameInstance); 
        if (gameInstance.GetCurrentPlayer() == EGamePiece.X.ToString()) 
        { 
            WriteInColour($"\n{gameInstance.GetCurrentPlayer()}'s turn\n", "red");
        }
        else 
        {
                WriteInColour($"\n{gameInstance.GetCurrentPlayer()}'s turn\n", "blue"); 
        }
        
        if (!gameInstance.FindGrid(out var gridX, out var gridY)) 
        {
                Console.WriteLine("\nNo grid i guess\n");
                return "";
        }
        //is game over?
        if (CheckForWin(gameInstance, gridX, gridY)) 
        {
                return ""; 
        }
        //shows the choices for play and gets users choice (verifies that input is an integer)
        return AskAction(gameInstance);
    }

    private static EGameMode ChooseGamemode()
    {
        var gameModes = new List<MenuItem>();
        
        gameModes.Add(new MenuItem()
        {
            Shortcut = "1",
            Title = "Player v Player",
            MenuItemAction = () => EGameMode.Pvp.ToString(),
        });
        gameModes.Add(new MenuItem()
        {
            Shortcut = "2",
            Title = "Player v Pc",
            MenuItemAction = () => EGameMode.Pvpc.ToString(),
        });
        gameModes.Add(new MenuItem()
        {
            Shortcut = "3",
            Title = "Pc v Pc",
            MenuItemAction = () => EGameMode.Pcvpc.ToString(),
        });
        
        var gameModeMenu = new Menu(
            EMenuLevel.Main,
            "Choose Action:",
            gameModes, 
            isCustomMenu: true);

        var chosenGamemode = gameModeMenu.Run();
        
        if (chosenGamemode == EGameMode.Pvpc.ToString())
        {
            return EGameMode.Pvpc;
        }

        if (chosenGamemode == EGameMode.Pcvpc.ToString())
        {
            return EGameMode.Pcvpc;
        }

        return EGameMode.Pvp;
    }

    private static string ChooseConfig()
    {
        var configMenuItems = new List<MenuItem>();

        for (var i = 0; i < _configRepository.GetConfigurationNames().Count; i++)
        {
            var returnValue = i.ToString();
            configMenuItems.Add(new MenuItem()
            {
                Title = _configRepository.GetConfigurationNames()[i],
                Shortcut = (i + 1).ToString(),
                MenuItemAction = () => returnValue
            });
        }

        var configMenu = new Menu(EMenuLevel.Secondary,
            "TIC-TAC-TWO - choose game configuration",
            configMenuItems,
            isCustomMenu: true
        );

        return configMenu.Run();
    }
    
    private static string ChooseSavedGame()
    {

        if (_gameRepository.GetSaveNames().Count == 0)
        {
            Console.WriteLine("No saved games found");
            return "";
        }
        
        var savedGameMenuItems = new List<MenuItem>();

        for (var i = 0; i < _gameRepository.GetSaveNames().Count; i++)
        {
            var returnValue = i.ToString();
            savedGameMenuItems.Add(new MenuItem()
            {
                Title = _gameRepository.GetSaveNames()[i],
                Shortcut = (i + 1).ToString(),
                MenuItemAction = () => returnValue
            });
        }

        var saveMenu = new Menu(EMenuLevel.Secondary,
            "TIC-TAC-TWO - game save file",
            savedGameMenuItems,
            isCustomMenu: true
        );

        return saveMenu.Run();
    }
    
    private static string AskAction(TicTacTwoBrain gameInstance)
    {
        var actionMenuItems = new List<MenuItem>();
        
        actionMenuItems.Add(new MenuItem()
        {
            Shortcut = "S",
            Title = "Save game and return to menu", 
            MenuItemAction = () => SaveNexit(gameInstance),
        });
        actionMenuItems.Add(new MenuItem()
        {
            Shortcut = "R",
            Title = "Reset board", 
            MenuItemAction = () => Reset(gameInstance),
        });
        actionMenuItems.Add(new MenuItem()
        {
            Shortcut = "M",
            Title = "Make a move",
            MenuItemAction = () => MakingAMove(gameInstance),
        });

        if (gameInstance.IsMoveGridOrPieceAllowed())
        {
            actionMenuItems.Add(new MenuItem()
            {
                Shortcut = "G",
                Title = "Move grid",
                MenuItemAction = () => MovingGrid(gameInstance),
            });
            actionMenuItems.Add(new MenuItem()
            {
                Shortcut = "P",
                Title = "Move existing piece", 
                MenuItemAction = () => MovingAPiece(gameInstance),
            });
        }
        
        var actionMenu = new Menu(
            EMenuLevel.Main,
            "Choose Action:",
            actionMenuItems, 
            isCustomMenu: true);
        
        return actionMenu.Run();
    }

    private static bool CheckCoordinateInput(string input, out int x, out int y)
    {
        x = 0;
        y = 0;
        if (input.Count(c => c == ',') != 1)
        {
            return false;
        }

        var inputSplit = input.Split(',');

        if (inputSplit.Length == 2 &&
            int.TryParse(inputSplit[0].Trim(), out x) &&
            int.TryParse(inputSplit[1].Trim(), out y))
        {
            return true;
        }

        return false;
    }

    private static string MakingAMove(TicTacTwoBrain gameInstance)
    {
        Console.Write("Give coordinates <x,y>:");
        var input = Console.ReadLine()!;
        Console.Clear();
        if (CheckCoordinateInput(input, out var inputX, out var inputY))
        {
            if (!gameInstance.MakeAMove(inputX, inputY))
            {
                AskForBetter();
            }
        }
        else
        {
            BeDisappointedAtCoords();
        }
        
        return "12345678";
    }

    private static string MovingGrid(TicTacTwoBrain gameInstance)
    {
        Console.Write("Give coordinates (grids top left corner) <x,y>:");
        var input = Console.ReadLine()!;
        if (CheckCoordinateInput(input, out var inputX, out var inputY))
        {
            if (!gameInstance.MoveGrid(inputX, inputY))
            {
                AskForBetter();
            }
        }
        else
        {
            BeDisappointedAtCoords();
        }
        
        Console.Clear();
        
        return "12345678";
    }

    private static string MovingAPiece(TicTacTwoBrain gameInstance)
    {
        Console.Write("give coords where to take the piece from <x,y>");
        var older = Console.ReadLine()!;

        Console.Write("give coords where to place it <x,y>");
        var newer = Console.ReadLine()!;

        if (CheckCoordinateInput(older, out var inputXOld, out var inputYOld) &&
            CheckCoordinateInput(newer, out var inputXNew, out var inputYNew))
        {
            if (!gameInstance.MoveAPiece(inputXOld, inputYOld, inputXNew, inputYNew))
            {
                AskForBetter();
            }
        }
        else
        {
            Console.Clear();
            BeDisappointedAtCoords();
        }

        Console.Clear();
        
        return "12345678";
    }

    private static string Reset(TicTacTwoBrain gameInstance)
    {
        gameInstance.ResetGame();
        
        Console.Clear();

        return "12345678";
    }

    private static string SaveNexit(TicTacTwoBrain gameInstance)
    {
        if (!_loadGameTag)
        {
            SetGamePasswords(gameInstance);   
        }

        gameInstance.GetGamePasswords(out var xPass, out var oPass);
        
        _gameRepository.SaveGame(
            gameInstance.GetGameStateJson(),
            gameInstance.GetGameConfigName(),
            xPass,
            oPass
        );
        
        Console.Clear();

        return "S";
    }

    private static bool CheckForWin(TicTacTwoBrain gameInstance, int x, int y)
    {
        EGameStatus win = gameInstance.CheckForWin(x, y);
        switch (win)
        {
            case EGameStatus.Xwon:
                Console.Write("\nYay!!");
                WriteInColour("X WON!!!", "red");
                Console.WriteLine("Press any key to continue");
                Console.ReadKey();
                Console.Clear();
                return true;
            case EGameStatus.Owon:
                Console.Write("\nYay!!");
                WriteInColour("O WON!!!", "blue");
                Console.WriteLine("Press any key to continue");
                Console.ReadLine();
                Console.Clear();
                return true;
            case EGameStatus.Draw:
                Console.WriteLine("\nIts a draw. Continue til someone wins!");
                break;
            case EGameStatus.Play:
                break;
        }

        return false;
    }

    private static void BeDisappointedAtCoords()
    {
        WriteInColour("You had the format shown right in front of you", "yellow");
        WriteInColour("I'm not mad, I'm just disappointed in you", "yellow");
        WriteInColour("As is your dad...", "yellow");
    }

    private static void AskForBetter()
    {
        Console.Clear();
        WriteInColour("Do Better!!!", "yellow");
    }

    /*private static bool FindGrid(TicTacTwoBrain gameInstance, out int x, out int y)
    {
        for (var i = 0; i < gameInstance.DimX; i++)
        {
            for (var j = 0; j < gameInstance.DimY; j++)
            {
                if (gameInstance.GameGrid[i][j] == EGameGrid.Grid)
                {
                    x = i;
                    y = j;
                    return true;
                }
            }
        }

        x = 0;
        y = 0;
        return false;
    }*/

    private static void SetGamePasswords(TicTacTwoBrain gameInstance)
    {
        if (gameInstance.GetGameMode() == EGameMode.Pvp)
        {
            string? xPasswrd;
            string? oPasswrd;
            Console.WriteLine("please enter passwords for both players (necessary for web play)\n");
            do
            {
                Console.WriteLine("enter password for player X");
                xPasswrd = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(xPasswrd)) continue;
                break;
            } while (true);

            do
            {
                Console.WriteLine("enter password for player O");
                oPasswrd = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(oPasswrd) && oPasswrd != xPasswrd) continue;
                break;
            } while (true);
            
            gameInstance.SetGamePasswords(xPasswrd, oPasswrd);
        }
        else if (gameInstance.GetGameMode() == EGameMode.Pvpc)
        {
            string? xPasswrd;
            
            Console.WriteLine("please enter password for player (necessary for web play)\n");
            do
            {
                Console.WriteLine("enter password for player X");
                xPasswrd = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(xPasswrd) && xPasswrd != "foobar") continue;
                break;
            } while (true);

            gameInstance.SetGamePasswords(xPasswrd, "foobar");
        }
    }

    private static void WriteInColour(string txt, string colour)
    {
        switch (colour)
        {
            case "yellow":
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                break;
            }
            case "red":
            {
                Console.ForegroundColor = ConsoleColor.Red;
                break;
            }
            case "blue":
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                break;
            }
        }
        Console.WriteLine(txt);
        Console.ResetColor();
    }
    
}