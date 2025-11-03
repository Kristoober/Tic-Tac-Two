using Domain;

namespace GameBrain;

public class WinCheckBrain
{
    public static void CheckForWin(int x, int y, GameState gameState)
    {
        var winCon = gameState.GameConfiguration.WinCondition;
        
        CheckRows(x, y, gameState, winCon);
        if (gameState.GameStatus == EGameStatus.Draw ||
            gameState.GameStatus == EGameStatus.Owon ||
            gameState.GameStatus == EGameStatus.Xwon)
        {
            return;
        }
        
        CheckColumns(x, y, gameState, winCon);
        if (gameState.GameStatus == EGameStatus.Draw ||
            gameState.GameStatus == EGameStatus.Owon ||
            gameState.GameStatus == EGameStatus.Xwon)
        {
            return;
        }
        
        CheckDiagonals(x, y, gameState, winCon);
    }
    private static void CheckRows(int x, int y, GameState gameState, int winCon)
    {
        for (var z = 0; z < winCon; z++)
        {
            var xCount = 0;
            var oCount = 0;
            for (var q = 0; q < winCon; q++)
            {
                if (gameState.GameBoard[x + q][y + z] == EGamePiece.O && gameState.GameStatus != EGameStatus.Owon)
                {
                    oCount++;
                }
                else if (gameState.GameBoard[x + q][y + z] == EGamePiece.X && gameState.GameStatus != EGameStatus.Xwon)
                {
                    xCount++;
                }
                IfWall(xCount, oCount, gameState, winCon);
                if (gameState.GameStatus == EGameStatus.Draw)
                {
                    return;
                }
            }
        }
    }

    private static void CheckColumns(int x, int y, GameState gameState, int winCon)
    {
        for (var z = 0; z < winCon; z++)
        {
            var xCount = 0;
            var oCount = 0;
            for (var q = 0; q < winCon; q++)
            {
                if (gameState.GameBoard[x + z][y + q] == EGamePiece.O && gameState.GameStatus != EGameStatus.Owon)
                {
                    oCount++;
                }
                else if (gameState.GameBoard[x + z][y + q] == EGamePiece.X && gameState.GameStatus != EGameStatus.Xwon)
                {
                    xCount++;
                }
                IfWall(xCount, oCount, gameState, winCon);
                if (gameState.GameStatus == EGameStatus.Draw)
                {
                    return;
                }
            }
        }
    }

    private static void CheckDiagonals(int x, int y, GameState gameState, int winCon)
    {
        Diag1(x, y, gameState, winCon);

        Diag2(x, y, gameState, winCon);
    }

    private static void Diag1(int x, int y, GameState gameState, int winCon)
    {
        var oCount = 0;
        var xCount = 0;
        for (var i = 0; i < winCon; i++)
        {
            if (gameState.GameBoard[x + i][y + i] == EGamePiece.O)
            {
                oCount++;
            }
            else if (gameState.GameBoard[x + i][y + i] == EGamePiece.X)
            {
                xCount++;
            }
            if (xCount == winCon)
            {
                gameState.GameStatus = EGameStatus.Xwon;
            }
            else if (oCount == winCon)
            {
                gameState.GameStatus = EGameStatus.Owon;
            }
        }
    }

    private static void Diag2(int x, int y, GameState gameState, int winCon)
    {
        var oCount = 0;
        var xCount = 0;
        var i = 0;
        for (var j = winCon - 1; j >= 0; j--)
        {
            if (gameState.GameBoard[x + j][y + i] == EGamePiece.O)
            {
                oCount++;
            }
            else if (gameState.GameBoard[x + j][y + i] == EGamePiece.X)
            {
                xCount++;
            }

            if (xCount == winCon)
            {
                gameState.GameStatus = EGameStatus.Xwon;
            }
            else if (oCount == winCon)
            {
                gameState.GameStatus = EGameStatus.Owon;
            }

            i++;
        }
    }

    private static void IfWall(int xCount, int oCount, GameState gameState, int winCon)
    {
        if (xCount == winCon && gameState.GameStatus != EGameStatus.Owon)
        {
            gameState.GameStatus = EGameStatus.Xwon;
        }
        else if (oCount == winCon && gameState.GameStatus != EGameStatus.Xwon)
        {
            gameState.GameStatus = EGameStatus.Owon;
        }
        else if (xCount == winCon && gameState.GameStatus == EGameStatus.Owon)
        {
            gameState.GameStatus = EGameStatus.Draw;
        }
        else if (oCount == winCon && gameState.GameStatus == EGameStatus.Xwon)
        {
            gameState.GameStatus = EGameStatus.Draw;
        }
    }
}