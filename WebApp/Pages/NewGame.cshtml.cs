using System.ComponentModel.DataAnnotations;
using DAL;
using Domain;
using GameBrain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApp.Pages;

public class NewGame : PageModel
{
    private readonly IConfigRepository _configRepsitory;

    public NewGame(IConfigRepository configRepsitory)
    {
        _configRepsitory = configRepsitory;
    }
    
    [BindProperty(SupportsGet = true)]
    public string? Error { get; set; }

    public SelectList ConfigSelectList { get; set; } = default!;

    public SelectList GameModeSelectList { get; set; } = default!;
    
    [BindProperty]
    [Display(Name = "Configuration")]
    public string? ConfigName { get; set; }

    [BindProperty]
    public EGameMode GameMode { get; set; }
    
    [BindProperty]
    [Display(Name = "X Password")]
    public string? XPassword { get; set; }

    [BindProperty]
    [Display(Name = "O Password")] 
    public string? OPassword { get; set; }

    public void OnGet()
    {
        var selectListData = _configRepsitory.GetConfigurationNames()
            .Select(name => new { id = name, value = name })
            .ToList();

        ConfigSelectList = new SelectList(selectListData, "id", "value");
        
        var gameModes = Enum.GetValues(typeof(EGameMode))
            .Cast<EGameMode>()
            .Select(mode => new { id = mode.ToString(), value = mode.ToString() })
            .ToList();
        
        GameModeSelectList = new SelectList(gameModes, "id", "value");
    }

    public IActionResult OnPost()
    {
        XPassword = XPassword?.Trim();

        OPassword = OPassword?.Trim();
        
        if (!string.IsNullOrWhiteSpace(XPassword) && !string.IsNullOrWhiteSpace(OPassword) && 
            !string.IsNullOrWhiteSpace(ConfigName) && XPassword != OPassword)
        {
            return RedirectToPage("./GameBoard", new { 
                xPassword = XPassword, oPassword = OPassword, configname = ConfigName, currentPlayer = EGamePiece.X,
                isLoadedGame = false, gameMode = GameMode
            });
        }

        Error = "Please provide passwords (can't match) and select a configuration";

        return Page();
    }
}