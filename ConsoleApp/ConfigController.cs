using DAL;
using Domain;

namespace ConsoleApp;

public static class ConfigController
{
    private static IConfigRepository _configRepository = default!;
    private const int Minimum = 3;
    private const int Maximum = 50;

    public static string MainLoop(IConfigRepository configRepository)
    {
        Console.Clear();
        
        _configRepository = configRepository;
        
        var newConfig = new GameConfig();

        newConfig.Name = GetConfigName();

        newConfig.BoardSizeWidth = GetInteger("Board Width",
                                            newConfig.BoardSizeWidth,
                                                Minimum,
                                                Maximum);
        
        newConfig.BoardSizeHeight = GetInteger("Board Height",
                                            newConfig.BoardSizeHeight,
                                                Minimum,
                                                Maximum);

        newConfig.WinCondition = GetInteger("Win condition",
                                            newConfig.WinCondition,
                                                Minimum,
                                                GetWinConditionMax(newConfig.BoardSizeWidth, newConfig.BoardSizeHeight));

        newConfig.NoOfXPieces = GetInteger("Number of X pieces",
                                        newConfig.WinCondition + 1,
                                        newConfig.WinCondition,
                                        newConfig.BoardSizeWidth * newConfig.BoardSizeHeight / 2 + 1);

        newConfig.NoOfOPieces = GetInteger("Number of O pieces",
                                            newConfig.WinCondition + 1,
                                            newConfig.WinCondition,
                                            newConfig.BoardSizeWidth * newConfig.BoardSizeHeight / 2 + 1);

        newConfig.MovePieceAfterNMoves = GetInteger("Allow moving pieces after n moves (0 to disable)", 
                                                newConfig.MovePieceAfterNMoves,
                                                0,
                                                newConfig.NoOfOPieces + newConfig.NoOfXPieces);
        
        _configRepository.CreateNewGameConfig(newConfig);

        return "";
    }

    private static bool ContainsInvalidFileNameChars(string name)
    {
        char[] invalidChars = Path.GetInvalidFileNameChars();
        return name.Any(ch => invalidChars.Contains(ch));
    }

    private static string GetConfigName()
    {
        string? name;
        char[] invalidChars = Path.GetInvalidFileNameChars();
        bool nameExists = true;
        do
        {
            Console.WriteLine("Enter configuration name: ");
            Console.Write(">");
            name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name) || ContainsInvalidFileNameChars(name))
            {
                Console.WriteLine("Invalid Configuration name");
                Console.WriteLine("Avoid empty names and invalid characters");
                Console.WriteLine($"invalid characters: {String.Join(" ", invalidChars)}");
                continue;
            }

            nameExists = _configRepository.DoesConfNameExist(name);

            if (nameExists)
            {
                nameExists = ConfirmOverwrite(name);
            }
        } while (nameExists);

        return name!;
    }

    private static bool ConfirmOverwrite(string name)
    {
        Console.WriteLine($"The configuration name {name} already exists");
        Console.WriteLine("Do you want to overwrite the existing configuration?");
        Console.Write("(y/n) >");
        string answer;
        do
        {
            answer = Console.ReadLine()!.ToLower();
            if (answer is "y" or "n")
            {
                continue;
            }
            Console.WriteLine("please enter y for yes and n for no");
            Console.Write("(y/n) >");
        } while (answer != "y" && answer != "n");

        if (answer != "n")
        {
            return false;
        }
        Console.WriteLine("Please provide a new configuration name");
        return true;

    }

    private static int GetInteger(string prompt, int defaultVal, int min, int max = int.MaxValue)
    {
        int value;
        string userInput;

        do
        {
            Console.WriteLine($"{prompt} (default: {defaultVal}, range: {min}-{max})");
            Console.Write(">");
            userInput = Console.ReadLine()!;

            if (string.IsNullOrWhiteSpace(userInput))
            {
                return defaultVal;
            }
        } while (!int.TryParse(userInput, out value) || value < min || value > max);

        return value;
    }
    
    private static int GetWinConditionMax(int width, int height)
    {
        return width < height ? width : height;
    }
}
