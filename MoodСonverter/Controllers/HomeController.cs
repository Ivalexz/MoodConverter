using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MoodСonverter.Models;
using MoodConverter.Services;
 
namespace MoodСonverter.Controllers;
 
public class HomeController : Controller
{
    private readonly MoodConverterService _moodConverterService;
 
    public HomeController(MoodConverterService moodConverterService)
    {
        _moodConverterService = moodConverterService;
    }
 
    private void PopulateMoods(string? selected = null)
    {
        var moods = _moodConverterService.GetMoods();
        ViewBag.Moods = new SelectList(
            moods.Select(m => new SelectListItem { Value = m, Text = m }),
            "Value", "Text", selected);
    }
 
    [HttpGet]
    public IActionResult Index()
    {
        PopulateMoods();
        return View(new MoodConverterModel());
    }
 
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(MoodConverterModel model)
    {
        PopulateMoods(model.SelectedMood);
 
        if (!ModelState.IsValid)
            return View(model);
 
        model.ConvertedText = _moodConverterService.Convert(model.InputText, model.SelectedMood);
        return View(model);
    }
}