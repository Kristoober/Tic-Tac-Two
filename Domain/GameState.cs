namespace Domain;

public class GameState
{
    public EGamePiece [][] GameBoard { get; set; }
    public EGamePiece NextMoveBy { get; set; }
    public EGameGrid [][] GameGrid { get; set; }
    
    public EGameStatus GameStatus { get; set; }
    
    public GameConfig GameConfiguration { get; set; }

    public int XPieceCount { get; set; }
    public int OPieceCount { get; set; }

    public string XPassword { get; set; } = default!;
    public string OPassword { get; set; } = default!;
    
    public EGameMode GameMode { get; set; }

    public GameState(EGamePiece[][] gameBoard, GameConfig gameConfiguration, EGameGrid[][] gameGrid, 
                    int xPieceCount, int oPieceCount)
    {
        GameBoard = gameBoard;
        GameGrid = gameGrid;
        GameConfiguration = gameConfiguration;
        XPieceCount = xPieceCount;
        OPieceCount = oPieceCount;
        NextMoveBy = EGamePiece.X;
        GameStatus = EGameStatus.Play;
    }

    public override string ToString()
    {
        return System.Text.Json.JsonSerializer.Serialize(this);
    }
}