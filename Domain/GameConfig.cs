namespace Domain;

public record GameConfig()
{
    public int Id { get; set; }
    //the name of the config
    public string Name { get; set; } = default!;

    //boards dimensions
    public int BoardSizeWidth { get; set; } = 5;
    public int BoardSizeHeight { get; set; } = 5;

    //how many pieces each player has
    public int NoOfOPieces { get; set; } = 4;
    public int NoOfXPieces { get; set; } = 4;
    
    //how many pieces in straight to win the game
    public int WinCondition { get; set; } = 3;
    
    //0 means disabled
    public int MovePieceAfterNMoves { get; set; } = 4;

    public override string ToString() =>
        $"Board {BoardSizeWidth}x{BoardSizeHeight}, " +
        $"to win: {WinCondition}, " +
        $"X: {NoOfXPieces} pieces, " +
        $"O: {NoOfOPieces} pieces, " +
        $"can move piece after {MovePieceAfterNMoves} moves";
}