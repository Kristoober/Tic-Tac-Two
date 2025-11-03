using Domain;

namespace GameBrain;

public class TicTacTwoBrain
{
    private int _xPieceCount;
    private int _oPieceCount;

    private GameState _gameState;

    public TicTacTwoBrain(GameConfig gameConfig)
    {
        var gameBoard = new EGamePiece[gameConfig.BoardSizeWidth][];
        for (var x = 0; x < gameBoard.Length; x++)
        {
            gameBoard[x] = new EGamePiece[gameConfig.BoardSizeHeight];
        }

        var gamGrid = new EGameGrid[gameConfig.BoardSizeWidth][];
        for (var y = 0; y < gamGrid.Length; y++)
        {
            gamGrid[y] = new EGameGrid[gameConfig.BoardSizeHeight];
        }

        _gameState = new GameState(
            gameBoard,
            gameConfig,
            gamGrid,
            _xPieceCount,
            _oPieceCount
        );
    }

    public bool IsMoveGridOrPieceAllowed()
    {
        return (_xPieceCount + _oPieceCount) >= _gameState.GameConfiguration.MovePieceAfterNMoves;
    }
    
    public string GetCurrentPlayer()
    {
        return _gameState.NextMoveBy == EGamePiece.X ? "X" : "O";
    }

    public void SetGameState(GameState gameState)
    {
        _gameState = gameState;
        
        _xPieceCount = _gameState.XPieceCount;
        _oPieceCount = _gameState.OPieceCount;
        
    }

    public string GetGameStateJson()
    {
        return _gameState.ToString();
    }

    public string GetGameConfigName()
    {
        return _gameState.GameConfiguration.Name;
    }

    public EGamePiece[][] GameBoard
    {
        get => GetBoard();
        private set => _gameState.GameBoard = value;
    }

    public EGameGrid[][] GameGrid
    {
        get => GetGrid();
        private set => _gameState.GameGrid = value;
    }

    public int DimX => _gameState.GameBoard.Length;
    public int DimY => _gameState.GameBoard[1].Length;

    private EGamePiece[][] GetBoard()
    {
        var copyOfBoard = new EGamePiece[_gameState.GameBoard.Length][];

        for (var x = 0; x < _gameState.GameBoard.Length; x++)
        {
            copyOfBoard[x] = new EGamePiece[_gameState.GameBoard[x].Length];
            for (var y = 0; y < _gameState.GameBoard[x].Length; y++)
            {
                copyOfBoard[x][y] = _gameState.GameBoard[x][y];
            }
        }

        return copyOfBoard;
    }

    private EGameGrid[][] GetGrid()
    {
        var copyOfGridBoard = new EGameGrid[_gameState.GameGrid.Length][];

        for (var x = 0; x < _gameState.GameGrid.Length; x++)
        {
            copyOfGridBoard[x] = new EGameGrid[_gameState.GameGrid[x].Length];
            for (var y = 0; y < _gameState.GameGrid[x].Length; y++)
            {
                copyOfGridBoard[x][y] = _gameState.GameGrid[x][y];
            }
        }

        return copyOfGridBoard;
    }
    public EGameStatus CheckForWin(int x, int y)
    {
        _gameState.GameStatus = EGameStatus.Play;
        WinCheckBrain.CheckForWin(x, y, _gameState);
        return _gameState.GameStatus;
    }

    public void AiMove(int gridX, int gridY)
    {
        AiBrain.MakeAiMove(this, _gameState, gridX, gridY);
    }
    
//======================================================================    
    
    public void InitGrid()
    {
        var x = CalcGridStartCords(_gameState.GameConfiguration.BoardSizeWidth);
        var y = CalcGridStartCords(_gameState.GameConfiguration.BoardSizeHeight);
        for (var z = 0; z < _gameState.GameConfiguration.WinCondition; z++)
        {
            for (var q = 0; q < _gameState.GameConfiguration.WinCondition; q++)
            {
                _gameState.GameGrid[x + q][y + z] = EGameGrid.Grid;
            }
        }
    }

    public bool MoveGrid(int x, int y)
    {
        if (x + _gameState.GameConfiguration.WinCondition > DimX || x < 0 ||
            y + _gameState.GameConfiguration.WinCondition > DimY || y < 0)
        {
            return false;
        }

        if ((_xPieceCount + _oPieceCount) < _gameState.GameConfiguration.MovePieceAfterNMoves)
        {
            Console.WriteLine("You can't move the grid yet");
            return false;
        }

        ClearGrid();

        for (var z = 0; z < _gameState.GameConfiguration.WinCondition; z++)
        {
            for (var q = 0; q < _gameState.GameConfiguration.WinCondition; q++)
            {
                _gameState.GameGrid[x + q][y + z] = EGameGrid.Grid;
            }
        }

        _gameState.NextMoveBy = _gameState.NextMoveBy == EGamePiece.X ? EGamePiece.O : EGamePiece.X;

        return true;
    }

    private void ClearGrid()
    {
        for (var x = 0; x < _gameState.GameGrid.Length; x++)
        {
            for (var y = 0; y < _gameState.GameGrid[x].Length; y++)
            {
                _gameState.GameGrid[x][y] = EGameGrid.Empty;
            }
        }
    }
    
    private int CalcGridStartCords(int x)
    {
        return (x / 2) - (_gameState.GameConfiguration.WinCondition / 2);
    }
    
//==============================================================================    

    public bool MakeAMove(int x, int y)
    {
        if (x < 0 || x >= DimX ||
            y < 0 || y >= DimY ||
            _gameState.GameBoard[x][y] != EGamePiece.Empty)
        {
            Console.WriteLine("Invalid coordinates");
            return false;
        }

        if (_gameState.NextMoveBy == EGamePiece.X && _xPieceCount >= _gameState.GameConfiguration.NoOfXPieces)
        {
            Console.WriteLine("C'mon X you're out of pieces");
            return false;
        }

        if (_gameState.NextMoveBy == EGamePiece.O && _oPieceCount >= _gameState.GameConfiguration.NoOfOPieces)
        {
            Console.WriteLine("Cm'on O you're out of pieces");
            return false;
        }

        _gameState.GameBoard[x][y] = _gameState.NextMoveBy;

        if (_gameState.NextMoveBy == EGamePiece.X)
        {
            _xPieceCount++;
            _gameState.XPieceCount = _xPieceCount;
        }
        else
        {
            _oPieceCount++;
            _gameState.OPieceCount = _oPieceCount;
        }

        //flip to next piece
        _gameState.NextMoveBy = _gameState.NextMoveBy == EGamePiece.X ? EGamePiece.O : EGamePiece.X;

        return true;
    }

    public bool MoveAPiece(int oldX, int oldY, int x, int y)
    {
        if (!CheckPieceMoveInputs(oldX, oldY, x, y))
        {
            return false;
        }
        _gameState.GameBoard[oldX][oldY] = EGamePiece.Empty;
        _gameState.GameBoard[x][y] = _gameState.NextMoveBy;

        _gameState.NextMoveBy = _gameState.NextMoveBy == EGamePiece.X ? EGamePiece.O : EGamePiece.X;

        return true;
    }

    private bool CheckPieceMoveInputs(int oldX, int oldY, int x, int y)
    {
        if ((_xPieceCount + _oPieceCount) < _gameState.GameConfiguration.MovePieceAfterNMoves)
        {
            Console.WriteLine($"{_gameState.NextMoveBy} you can't move your pieces yet");
            return false;
        }
        
        if (x < 0 || oldX < 0 || x >= DimX || oldX >= DimX ||
            y < 0 || oldY < 0 || y >= DimY || oldY >= DimY)
        {
            Console.WriteLine("Coordinate(s) out of bounds");
            return false;
        }

        if (_gameState.GameBoard[x][y] != EGamePiece.Empty)
        {
            Console.WriteLine("You can't just place pieces on other pieces thank you!");
            return false;
        }

        if (_gameState.GameBoard[oldX][oldY] == EGamePiece.Empty)
        {
            Console.WriteLine("What piece are you moving? There is no piece to pick up and move there!");
            return false;
        }
        if (_gameState.GameBoard[oldX][oldY] != _gameState.NextMoveBy)
        {
            Console.WriteLine("You can't move your opponents pieces!");
            return false;
        }

        return true;
    }

    public void ResetGame()
    {
        MoveGrid(CalcGridStartCords(DimX), CalcGridStartCords(DimY));
        _gameState.GameBoard = new EGamePiece[_gameState.GameConfiguration.BoardSizeWidth][];
        for (var x = 0; x < _gameState.GameBoard.Length; x++)
        {
            _gameState.GameBoard[x] = new EGamePiece[_gameState.GameConfiguration.BoardSizeHeight];
        }

        _gameState.NextMoveBy = EGamePiece.X;
        _xPieceCount = 0;
        _gameState.XPieceCount = _xPieceCount;
        _oPieceCount = 0;
        _gameState.OPieceCount = _oPieceCount;
    }

    public void SetGamePasswords(string xPass, string oPass)
    {
        _gameState.XPassword = xPass;
        _gameState.OPassword = oPass;
    }

    public void SetGameMode(EGameMode gameMode)
    {
        _gameState.GameMode = gameMode;
    }

    public EGameMode GetGameMode()
    {
        return _gameState.GameMode;
    }

    public void GetGamePasswords(out string xPass, out string oPass)
    {
        xPass = _gameState.XPassword;
        oPass = _gameState.OPassword;
    }

    public bool FindGrid(out int gridX, out int gridY)
    {
        gridX = 0;
        gridY = 0;
        
        for (var i = 0; i < DimX; i++)
        {
            for (var j = 0; j < DimY; j++)
            {
                if (GameGrid[i][j] == EGameGrid.Grid)
                {
                    gridX = i;
                    gridY = j;
                    return true;
                }
            }
        }
        
        return false;
    }

    public void SetGameStatus(EGameStatus gameStatus)
    {
        _gameState.GameStatus = gameStatus;
    }
}