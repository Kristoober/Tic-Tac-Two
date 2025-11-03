using DAL;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class CreateConfig : PageModel
{
    private readonly IConfigRepository _configRepository;

    [BindProperty] public GameConfig NewConfig { get; set; } = default!;

    public CreateConfig(IConfigRepository configRepository)
    {
        _configRepository = configRepository;
    }

    public void OnGet()
    {
        
    }

    public IActionResult OnPost()
    {
        const int min = 3; 
        const int max = 50;
        if (
            NewConfig.BoardSizeWidth < min || NewConfig.BoardSizeWidth > max ||
            NewConfig.BoardSizeHeight < min || NewConfig.BoardSizeHeight > max ||
            NewConfig.WinCondition < min || NewConfig.WinCondition > NewConfig.BoardSizeWidth || NewConfig.WinCondition > NewConfig.BoardSizeHeight ||
            NewConfig.NoOfOPieces < NewConfig.WinCondition || NewConfig.NoOfOPieces > (NewConfig.BoardSizeWidth * NewConfig.BoardSizeHeight / 2 + 1) || 
            NewConfig.NoOfXPieces < NewConfig.WinCondition || NewConfig.NoOfXPieces > (NewConfig.BoardSizeWidth * NewConfig.BoardSizeHeight / 2 + 1) ||
            NewConfig.MovePieceAfterNMoves < 0 || NewConfig.MovePieceAfterNMoves > (NewConfig.NoOfOPieces + NewConfig.NoOfXPieces - 2)
            )
        {
            return Page();
        }
        
        _configRepository.CreateNewGameConfig(NewConfig);

        return RedirectToPage("./ConfigMan");
    }
}