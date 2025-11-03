using System.ComponentModel.DataAnnotations;

namespace Domain;

public class ConfigEntity
{
    public int Id { get; set; }
    
    [MaxLength(128)]
    public string ConfigName { get; set; } = "";
    
    public int BoardSizeWidth { get; set; }
    public int BoardSizeHeight { get; set; }

    //how many pieces each player has
    public int NoOfOPieces { get; set; }
    public int NoOfXPieces { get; set; }
    
    //how many pieces in straight to win the game
    public int WinCondition { get; set; }
    
    //0 means disabled
    public int MovePieceAfterNMoves { get; set; }
    
    /*public string SerializedJsonString { get; set; } = "";*/
}

public class GameStateEntity
{
    public int Id { get; set; }
    public string GamestateName { get; set; } = "";

    public string XPassword { get; set; } = "";

    public string OPassword { get; set; } = "";
    public string SerializedJsonString { get; set; } = "";
}