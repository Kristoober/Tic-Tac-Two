using Domain;

namespace GameBrain;

public static class AiBrain
{
    private static readonly List<(int X, int Y)> PlacedXPiecesCords = new List<(int X, int Y)>();
    private static readonly List<(int X, int Y)> PlacedOPiecesCords = new List<(int X, int Y)>();
    public static void MakeAiMove(TicTacTwoBrain gameInstance, GameState gameState, int gridX, int gridY)
    {
        if (!gameInstance.IsMoveGridOrPieceAllowed() || (PlacedXPiecesCords.Count == 0 && PlacedOPiecesCords.Count == 0))
        {
            MakeRandMove(gameInstance, gameState, gridX, gridY);
        }
        else if (gameInstance.IsMoveGridOrPieceAllowed())
        {
            int menuChoice;
            if (gameState.OPieceCount < gameState.GameConfiguration.NoOfOPieces && gameState.NextMoveBy == EGamePiece.O)
            {
                menuChoice = GenerateRandomNumber(1, 11);
            }
            else if (gameState.XPieceCount < gameState.GameConfiguration.NoOfXPieces && gameState.NextMoveBy == EGamePiece.X)
            {
                menuChoice = GenerateRandomNumber(1, 11);
            }
            else
            {
                menuChoice = GenerateRandomNumber(6, 11);
            }

            switch (menuChoice)
            {
                case >= 1 and <= 5:
                    MakeRandMove(gameInstance, gameState, gridX, gridY);
                    break;
                case 6:
                    MoveGridRandom(gameInstance, gameState);
                    break;
                case >= 7 and <= 11:
                    MovePieceRandom(gameInstance, gameState, gridX, gridY);
                    break;
            }
        }
    }

    private static void MakeRandMove(TicTacTwoBrain gameInstance, GameState gameState, int gridX, int gridY)
    {
        bool yn;
        do
        {
            int y;
            int x;
            if (IsGridFull(gameState))
            {
                x = GenerateRandomNumber(0, gameInstance.DimX - 1);
                y = GenerateRandomNumber(0, gameInstance.DimY - 1);
            }
            else
            {
                x = GenerateRandomNumber(gridX, gridX + gameState.GameConfiguration.WinCondition - 1);
                y = GenerateRandomNumber(gridY, gridY + gameState.GameConfiguration.WinCondition - 1);
            }

            yn = gameInstance.MakeAMove(x, y); // this function flips the NextMoveBy
            
            //so these must also be flipped
            if (yn && gameState.NextMoveBy == EGamePiece.O)
            {
                PlacedXPiecesCords.Add((x, y));
            }

            if (yn && gameState.NextMoveBy == EGamePiece.X)
            {
                PlacedOPiecesCords.Add((x, y));
            }
        } while (!yn);
    }

    private static void MoveGridRandom(TicTacTwoBrain gameInstance, GameState gameState)
    {
        bool yn;

        do
        {
            var x = GenerateRandomNumber(0, gameState.GameConfiguration.BoardSizeWidth - gameState.GameConfiguration.WinCondition);
            var y = GenerateRandomNumber(0, gameState.GameConfiguration.BoardSizeHeight - gameState.GameConfiguration.WinCondition);

            yn = gameInstance.MoveGrid(x, y);
        } while (!yn);
    }

    private static void MovePieceRandom(TicTacTwoBrain gameInstance, GameState gameState, int gridX, int gridY)
    {
        bool yn;

        do
        {
            var chosenIndex = 0;
            var oldX = 0;
            var oldY = 0;
            
            if (gameState.NextMoveBy == EGamePiece.X)
            {
                chosenIndex = GenerateRandomNumber(0, PlacedXPiecesCords.Count - 1);
                (oldX, oldY) = PlacedXPiecesCords[chosenIndex]; 
            }
            else if (gameState.NextMoveBy == EGamePiece.O)
            {
                chosenIndex = GenerateRandomNumber(0, PlacedOPiecesCords.Count - 1);
                (oldX, oldY) = PlacedOPiecesCords[chosenIndex];
            }

            int x;
            int y;
            if (IsGridFull(gameState))
            {
                x = GenerateRandomNumber(0, gameInstance.DimX - 1);
                y = GenerateRandomNumber(0, gameInstance.DimY - 1);
            }
            else
            {
                x = GenerateRandomNumber(gridX, gridX + gameState.GameConfiguration.WinCondition - 1);
                y = GenerateRandomNumber(gridY, gridY + gameState.GameConfiguration.WinCondition - 1);
            }
            
            yn = gameInstance.MoveAPiece(oldX, oldY, x, y); // this function flips the NextMoveBy

            //so these must also be flipped
            if (yn && gameState.NextMoveBy == EGamePiece.X)
            {
                PlacedOPiecesCords[chosenIndex] = (x, y);
            }
            else if (yn && gameState.NextMoveBy == EGamePiece.O)
            {
                PlacedXPiecesCords[chosenIndex] = (x, y);
            }
        } while(!yn);
    }

    private static int GenerateRandomNumber(int min, int max)
    {
        Random random = new Random();
        return random.Next(min, max + 1);
    }

    private static bool IsGridFull(GameState gameState)
    {
        for (var i = 0; i < gameState.GameConfiguration.BoardSizeWidth; i++)
        {
            for (var j = 0; j < gameState.GameConfiguration.BoardSizeHeight; j++)
            {
                if (gameState.GameBoard[i][j] == EGamePiece.Empty)
                {
                    return false;
                }
            }
        }
        
        return true;
    }
}