﻿using Domain;
 using GameBrain;

namespace ConsoleUI;

public static class Visualizer
{
    public static void DisplayBoard(TicTacTwoBrain gameInstance)
    {
        Console.Write("y\\x"); // Offset for row numbers
        for (var x = 0; x < gameInstance.DimX; x++)
        {
            Console.Write($" {x}  ");
        }
        Console.WriteLine("\n");
        
        for (var y = 0; y < gameInstance.DimY; y++)
        {
            Console.Write($"{y}  ");
            
            for (var x = 0; x < gameInstance.DimX; x++)
            {
                Console.Write(" ");
                if (gameInstance.GameBoard[x][y] == EGamePiece.X)
                {
                    WriteInColour(PlaceGamepiece(gameInstance.GameBoard[x][y]), "red");
                }
                else if (gameInstance.GameBoard[x][y] == EGamePiece.O)
                {
                    WriteInColour(PlaceGamepiece(gameInstance.GameBoard[x][y]), "blue");
                }
                else
                {
                    Console.Write(PlaceGamepiece(gameInstance.GameBoard[x][y]));
                }
                Console.Write(" ");
                if (x == gameInstance.DimX - 1) continue;
                if (gameInstance.GameGrid[x][y] == EGameGrid.Grid && gameInstance.GameGrid[x + 1][y] == EGameGrid.Grid)
                {
                    WriteInColour("|", "green");
                }
                else
                {
                    Console.Write("|");
                }
            }

            Console.WriteLine();
            if (y == gameInstance.DimY - 1) continue;
            
            Console.Write("   ");
            for (var x = 0; x < gameInstance.DimX; x++)
            {
                if (gameInstance.GameGrid[x][y] == EGameGrid.Grid && gameInstance.GameGrid[x][y + 1] == EGameGrid.Grid)
                {
                    WriteInColour("---", "green");
                    if (x != gameInstance.DimX - 1 && gameInstance.GameGrid[x + 1][y] == EGameGrid.Grid)
                    {
                        WriteInColour("+", "green");
                    }
                    else if (x != gameInstance.DimX - 1)
                    {
                        Console.Write("+");
                    }
                }
                else
                {
                    Console.Write("---");
                    if (x != gameInstance.DimX - 1)
                    {
                        Console.Write("+");
                    }
                }
            }

            Console.WriteLine();
        }
    }

    private static string PlaceGamepiece(EGamePiece piece) =>
        piece switch
        {
            EGamePiece.O => "O",
            EGamePiece.X => "X",
            _ => " "
        };
    
    private static void WriteInColour(string txt, string colour)
    {
        switch (colour)
        {
            case "green":
            {
                Console.ForegroundColor = ConsoleColor.Green;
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
        Console.Write(txt);
        Console.ResetColor();
    }
}