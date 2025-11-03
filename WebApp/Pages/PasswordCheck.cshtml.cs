using DAL;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class PasswordCheck : PageModel
{
    private readonly IGameRepository _gameRepository;

    [BindProperty(SupportsGet = true)] public string GameName { get; set; } = default!;
    [BindProperty] public string Password { get; set; } = default!;

    public string OPassword { get; set; } = default!;

    public string XPassword { get; set; } = default!;

    public string SelectedConfig { get; set; } = default!;

    public GameState SelectedGameState { get; set; } = default!;
    
    public PasswordCheck(IGameRepository gameRepository)
    {
        _gameRepository = gameRepository;
    }
    
    public void OnGet()
    {
        if (string.IsNullOrWhiteSpace(GameName))
        {
            RedirectToPage("./LoadGames", new {error = "No Save Game name?"});
        }
    }

    public IActionResult OnPost()
    {
        SelectedGameState = _gameRepository.LoadGame(GameName);
        XPassword = SelectedGameState.XPassword;
        OPassword = SelectedGameState.OPassword;
        SelectedConfig = _gameRepository.GetSaveConfigName(GameName);
        
        if (!string.IsNullOrWhiteSpace(Password))
        {
            if (Password == XPassword)
            {
                return RedirectToPage("./GameBoard", new { gameName = GameName, currentPLayer = EGamePiece.X, 
                                                                    isLoadedGame = true, configName = SelectedConfig });
            }
            if (Password == OPassword)
            {
                return RedirectToPage("./GameBoard", new { gameName = GameName, currentPLayer = EGamePiece.O, 
                                                                    isLoadedGame = true, configName = SelectedConfig });
            }
        }

        return Page();
    }
}