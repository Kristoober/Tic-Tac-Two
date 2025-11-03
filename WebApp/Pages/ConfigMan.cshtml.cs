using DAL;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages;

public class ConfigMan : PageModel
{
    private readonly IConfigRepository _configRepository;
    
    public List<string> ConfigNames { get; set; } = default!;

    public List<GameConfig> Configs { get; set; } = [];

    public ConfigMan(IConfigRepository configRepository)
    {
        _configRepository = configRepository;
    }

    public void OnGet()
    {
        ConfigNames = _configRepository.GetConfigurationNames();

        foreach (var configName in ConfigNames)
        {
            var gameConfig = _configRepository.GetConfigurationByName(configName);
            Configs.Add(gameConfig);
        }
    }

    public IActionResult OnPost()
    {
        return RedirectToPage("./CreateConfig");
    }
}