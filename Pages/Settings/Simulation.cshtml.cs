using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MyApp.Services;

namespace MyApp.Pages.Settings;

public class SimulationModel : PageModel
{
    private readonly SimulationState _state;

    public SimulationModel(SimulationState state)
    {
        _state = state;
    }

    public SimulationState State => _state;

    public void OnGet() { }

    public IActionResult OnPostSetSpeed(double speed)
    {
        if (speed > 0) _state.SpeedMultiplier = speed;
        return RedirectToPage();
    }

    public IActionResult OnPostToggle()
    {
        _state.IsRunning = !_state.IsRunning;
        return RedirectToPage();
    }
}