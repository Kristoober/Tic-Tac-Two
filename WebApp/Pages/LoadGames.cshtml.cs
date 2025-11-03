using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class LoadGames : PageModel
{
    private readonly IGameRepository _gameRepository;

    public List<string> SaveGames { get; set; } = default!;
    [BindProperty] public string SelectedGameName { get; set; } = default!;
    
    [BindProperty(SupportsGet = true)] public string? Error { get; set; }

    public LoadGames(IGameRepository gameRepository)
    {
        _gameRepository = gameRepository;
    }
    
    public void OnGet()
    {
        SaveGames = _gameRepository.GetSaveNames();
    }

    public IActionResult OnPostSelect()
    {
        return RedirectToPage("./PasswordCheck", new {gameName = SelectedGameName});
    }
}
