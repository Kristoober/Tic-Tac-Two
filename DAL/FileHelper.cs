namespace DAL;

public class FileHelper
{
    public static string BasePath = Environment
                                        .GetFolderPath(Environment.SpecialFolder.UserProfile)
                                    + Path.DirectorySeparatorChar + "Tic-Tac-Two" + Path.DirectorySeparatorChar;
    
    public static string ConfigExtension = ".config.json";
    public static string GameExtension = ".game.json";
    public static string DbExtention = "app.db";
}