using DAL;
using Domain;
using GameBrain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class GameBoard : PageModel
{
    private readonly IConfigRepository _configRepository;
    private readonly IGameRepository _gameRepository;

    public GameBoard(IConfigRepository configRepository, IGameRepository gameRepository)
    {
        _configRepository = configRepository;
        _gameRepository = gameRepository;
    }

    [BindProperty(SupportsGet = true)] public bool IsLoadedGame { get; set; }
    [BindProperty(SupportsGet = true)] public bool IsMovingPiece { get; set; } = false;
    [BindProperty(SupportsGet = true)] public bool IsMovingGrid { get; set; }
    [BindProperty(SupportsGet = true)] public string? XPassword { get; set; }
    [BindProperty(SupportsGet = true)] public string? OPassword { get; set; }
    [BindProperty(SupportsGet = true)] public string? ConfigName { get; set; }
    [BindProperty(SupportsGet = true)] public string? GameName { get; set; }

    [BindProperty(SupportsGet = true)] public int OldX { get; set; }

    [BindProperty(SupportsGet = true)] public int OldY { get; set; }

    [BindProperty] public string? GameButton { get; set; }

    [BindProperty(SupportsGet = true)] public EGamePiece CurrentPLayer { get; set; }

    [BindProperty(SupportsGet = true)] public EGameMode GameMode { get; set; }

    [BindProperty] public EGameStatus GameStatus { get; set; } = EGameStatus.Play;

    public TicTacTwoBrain GameInstance { get; set; } = default!;

    public GameConfig? CurrentConfig { get; set; }

    public GameState CurrentState { get; set; } = default!;

    public bool CanYouMoveGridNPieces { get; set; }

    public IActionResult OnGet()
    {
        if (string.IsNullOrWhiteSpace(XPassword) || string.IsNullOrWhiteSpace(OPassword))
        {
            RedirectToPage("./NewGame", new { error = "Both passwords are required" });
        }

        CurrentConfig = _configRepository.GetConfigurationByName(ConfigName!);

        GameInstance = new TicTacTwoBrain(CurrentConfig);
        
        if (!IsLoadedGame)
        {
            GameInstance.InitGrid();
            CurrentState = System.Text.Json.JsonSerializer.Deserialize<GameState>(GameInstance.GetGameStateJson())!;

            if (GameMode == EGameMode.Pcvpc && GameStatus is EGameStatus.Play or EGameStatus.Draw)
            {
                GameInstance.FindGrid(out var gridX, out var gridY);
                GameInstance.SetGameMode(GameMode);
                GameInstance.SetGamePasswords(XPassword!, OPassword!);
                GameInstance.AiMove(gridX, gridY);
                _gameRepository.SaveGame(GameInstance.GetGameStateJson(), GameInstance.GetGameConfigName(), XPassword!, OPassword!);
                GameName = _gameRepository.GetSaveNameFromPasswords(OPassword!, XPassword!, ConfigName!);
                
                CurrentState = _gameRepository.LoadGame(GameName);
                GameInstance.SetGameState(CurrentState);
            }
        }
        else
        {
            if (string.IsNullOrWhiteSpace(GameName)) return Page();

            CurrentState = _gameRepository.LoadGame(GameName);
            GameInstance.SetGameState(CurrentState);
            GameInstance.SetGameMode(GameMode);
            if (GameInstance.FindGrid(out var gridX, out var gridY))
            {
                GameStatus = GameInstance.CheckForWin(gridX, gridY);
                if (GameStatus is EGameStatus.Owon or EGameStatus.Xwon) _gameRepository.SaveGame(
                                                                                                GameInstance.GetGameStateJson(),
                                                                                                GameInstance.GetGameConfigName(),
                                                                                                XPassword!, OPassword!
                                                                                                );
            }

            if (
                GameMode == EGameMode.Pvpc && CurrentPLayer != CurrentState.NextMoveBy &&
                GameStatus is EGameStatus.Play or EGameStatus.Draw
            )
            {
                GameInstance.AiMove(gridX, gridY);
                if (GameInstance.FindGrid(out gridX, out gridY)) GameStatus = GameInstance.CheckForWin(gridX, gridY);
                //GameInstance.SetGameStatus(GameStatus);
                _gameRepository.SaveGame(
                    GameInstance.GetGameStateJson(), GameInstance.GetGameConfigName(),
                    XPassword!, OPassword!
                );
                CurrentState = _gameRepository.LoadGame(GameName);
                GameInstance.SetGameState(CurrentState);
            }
        }

        if (CurrentState.XPieceCount + CurrentState.OPieceCount >= CurrentConfig.MovePieceAfterNMoves)
        {
            CanYouMoveGridNPieces = true;
        }
        
        return Page();
    }


    public IActionResult OnPostMove()
    {
        CurrentConfig = _configRepository.GetConfigurationByName(ConfigName!);
        GameInstance = new TicTacTwoBrain(CurrentConfig!);
        if (!IsLoadedGame)
        {
            InitNewGame();
        }
        else
        {
            InitLoadGame();
        }

        GameName = _gameRepository.GetSaveNameFromPasswords(OPassword!, XPassword!, ConfigName!);

        if (GameStatus == EGameStatus.Draw)
        {
            GameStatus = EGameStatus.Play;
        }

        if (CurrentState.NextMoveBy == CurrentPLayer && GameStatus == EGameStatus.Play && GameMode != EGameMode.Pcvpc)
        {
            if (!string.IsNullOrWhiteSpace(GameButton))
            {
                var coordinates = GameButton.Split(',');
                if (coordinates.Length == 2
                    && int.TryParse(coordinates[0], out var i)
                    && int.TryParse(coordinates[1], out var j))
                {
                    if (IsMovingGrid && i < CurrentConfig.BoardSizeWidth - CurrentConfig.WinCondition + 1 &&
                        j < CurrentConfig.BoardSizeHeight - CurrentConfig.WinCondition + 1)
                    {
                        if (!GameInstance.MoveGrid(i, j)) return Page();
                        _gameRepository.SaveGame(GameInstance.GetGameStateJson(), GameInstance.GetGameConfigName(),
                            XPassword!, OPassword!);
                        return RedirectToPage("./GameBoard", new
                        {
                            xPassword = XPassword, oPassword = OPassword, gameName = GameName, gameMode = GameMode,
                            configName = ConfigName, currentPLayer = CurrentPLayer, isLoadedGame = true,
                        });
                    }

                    if (IsMovingPiece && CurrentState.GameBoard[i][j] == EGamePiece.Empty)
                    {
                        if (!GameInstance.MoveAPiece(OldX, OldY, i, j)) return Page();
                        _gameRepository.SaveGame(GameInstance.GetGameStateJson(), GameInstance.GetGameConfigName(),
                            XPassword!, OPassword!);
                        return RedirectToPage("./GameBoard", new
                        {
                            xPassword = XPassword, oPassword = OPassword, gameName = GameName, gameMode = GameMode,
                            configName = ConfigName, currentPLayer = CurrentPLayer, isLoadedGame = true,
                            isMovingPiece = false,
                        });
                    }

                    if (CurrentState.GameBoard[i][j] == CurrentState.NextMoveBy &&
                        CurrentConfig.NoOfOPieces + CurrentConfig.NoOfXPieces >= CurrentConfig.MovePieceAfterNMoves)
                    {
                        return RedirectToPage("./GameBoard", new
                        {
                            xPassword = XPassword, oPassword = OPassword, gameName = GameName, configName = ConfigName,
                            currentPLayer = CurrentPLayer, isLoadedGame = true, isMovingPiece = true, oldX = i,
                            oldY = j, gameMode = GameMode,
                        });
                    }

                    if (CurrentState.GameBoard[i][j] == EGamePiece.Empty && !IsMovingGrid && !IsMovingPiece)
                    {
                        if (!GameInstance.MakeAMove(i, j)) return Page();
                        _gameRepository.SaveGame(GameInstance.GetGameStateJson(), GameInstance.GetGameConfigName(),
                            XPassword!, OPassword!);
                        // the game name has to be here because the first move before any saves is always placing a piece.
                        GameName = _gameRepository.GetSaveNameFromPasswords(OPassword!, XPassword!, ConfigName!);
                        return RedirectToPage("./GameBoard", new
                        {
                            xPassword = XPassword, oPassword = OPassword, gameName = GameName, gameMode = GameMode,
                            configname = ConfigName, currentPlayer = CurrentPLayer, isLoadedGame = true,
                        });
                    }
                }
            }
        }
        else
        {
            _gameRepository.SaveGame(GameInstance.GetGameStateJson(), GameInstance.GetGameConfigName(), XPassword!, OPassword!);
            RedirectToPage("./GameBoard", new
            {
                xPassword = XPassword, oPassword = OPassword, gameName = GameName, gameMode = GameMode,
                configname = ConfigName, currentPlayer = CurrentPLayer, isLoadedGame = true, error = "some error"
            });
        }

        return Page();
    }

    public IActionResult OnPostNewAiMove()
    {
        CurrentConfig = _configRepository.GetConfigurationByName(ConfigName!);
        GameInstance = new TicTacTwoBrain(CurrentConfig!);
        
        InitLoadGame();

        //GameName = _gameRepository.GetSaveNameFromPasswords(OPassword!, XPassword!, ConfigName!);
        
        if (GameStatus == EGameStatus.Draw)
        {
            GameStatus = EGameStatus.Play;
        }
        
        if (GameMode == EGameMode.Pcvpc)
        {
            if (GameStatus == EGameStatus.Play)
            {
                GameInstance.FindGrid(out var gridX, out var gridY);
                GameInstance.AiMove(gridX, gridY);
                
                _gameRepository.SaveGame(GameInstance.GetGameStateJson(), GameInstance.GetGameConfigName(), XPassword!, OPassword!);
            }
        }
        return RedirectToPage("./GameBoard", new{ 
            xPassword = XPassword, oPassword = OPassword, gameName = GameName, gameMode = GameMode,
            configname = ConfigName, currentPlayer = CurrentPLayer, isLoadedGame = true,
        });
    }

    private void InitNewGame()
    {
        CurrentState = System.Text.Json.JsonSerializer.Deserialize<GameState>(GameInstance.GetGameStateJson())!;
        GameInstance.InitGrid();
        if (GameMode == EGameMode.Pvpc)
        {
            GameInstance.SetGamePasswords(XPassword!, "foobar");
            OPassword = "foobar";
        }
        else
        {
            GameInstance.SetGamePasswords(XPassword!, OPassword!);
        }
    }

    private void InitLoadGame()
    {
        if (!string.IsNullOrWhiteSpace(GameName))
        {
            CurrentState = _gameRepository.LoadGame(GameName);
            XPassword = CurrentState.XPassword;
            OPassword = CurrentState.OPassword;
            GameMode = CurrentState.GameMode;
            GameStatus = CurrentState.GameStatus;
            GameInstance.SetGameState(CurrentState);
            //GameInstance.SetGameStatus(GameStatus);
        }
    }
}