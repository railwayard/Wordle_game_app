using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using dotnetWebApp.Models;
using dotnetWebApp.Services;

namespace dotnetWebApp.Controllers;

public class GameController : Controller
{
    private readonly GameService _gameService;

    public GameController(GameService gameService)
    {
        _gameService = gameService;
    }

    public IActionResult Index()
    // {
    //     var word = _gameService.GetDailyWord();

    //     if (HttpContext.Session.GetString("TargetWord") == null)
    //     {
    //         HttpContext.Session.SetString("TargetWord", word.Text);

    //         HttpContext.Session.SetString(
    //             "Guesses",
    //             JsonSerializer.Serialize(new List<string>())
    //         );

    //         HttpContext.Session.SetString(
    //             "Results",
    //             JsonSerializer.Serialize(new List<List<string>>())
    //         );
    //     }

    //     var model = new GameViewModel();

    //     return View(model);
    // }

    {
        // IST timezone
        var indiaTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
            DateTime.UtcNow,
            "India Standard Time"
        );

        string today = indiaTime.ToString("yyyy-MM-dd");

        // Check saved date
        var savedDate = HttpContext.Session.GetString("GameDate");

        // NEW DAY → reset everything
        if (savedDate != today)
        {
            HttpContext.Session.Clear();

            var word = _gameService.GetDailyWord();

            HttpContext.Session.SetString("TargetWord", word.Text);
            HttpContext.Session.SetString("GameDate", today);

            HttpContext.Session.SetInt32("Attempts", 0);

            HttpContext.Session.SetString("Guesses", "[]");
            HttpContext.Session.SetString("Results", "[]");

            HttpContext.Session.SetString("GameOver", "false");
        }

        // Load existing state
        var guessesJson = HttpContext.Session.GetString("Guesses");
        var resultsJson = HttpContext.Session.GetString("Results");

        var model = new GameViewModel
        {

        Guesses = guessesJson != null
            ? JsonSerializer.Deserialize<List<string>>(guessesJson)
                ?? new List<string>()
            : new List<string>(),

        Results = resultsJson != null
            ? JsonSerializer.Deserialize<List<List<string>>>(resultsJson)
                ?? new List<List<string>>()
            : new List<List<string>>(),


            IsGameOver = HttpContext.Session.GetString("GameOver") == "true"
        };

        return View(model);
    }



[HttpPost]
public IActionResult Check(GameViewModel model)
{
    // Stop playing if already finished
    if (HttpContext.Session.GetString("GameOver") == "true")
    {
        return RedirectToAction("Index");
    }

    var target = HttpContext.Session.GetString("TargetWord");

    if (target == null)
        return RedirectToAction("Index");

    var guesses = JsonSerializer.Deserialize<List<string>>(
        HttpContext.Session.GetString("Guesses")!
    ) ?? new List<string>();

    var results = JsonSerializer.Deserialize<List<List<string>>>(
        HttpContext.Session.GetString("Results")!
    ) ?? new List<List<string>>();

    // Validation
    if (string.IsNullOrWhiteSpace(model.CurrentGuess)
        || model.CurrentGuess.Length != 5)
    {
        model.Guesses = guesses;
        model.Results = results;

        return View("Index", model);
    }

    model.CurrentGuess = model.CurrentGuess.ToLower();

    // Check colors
    var result = _gameService.CheckGuess(
        model.CurrentGuess,
        target
    );

    // Save guess/result
    guesses.Add(model.CurrentGuess);
    results.Add(result);

    HttpContext.Session.SetString(
        "Guesses",
        JsonSerializer.Serialize(guesses)
    );

    HttpContext.Session.SetString(
        "Results",
        JsonSerializer.Serialize(results)
    );

    model.Guesses = guesses;
    model.Results = results;

    // WIN
    if (model.CurrentGuess == target)
    {
        model.IsWin = true;
        model.IsGameOver = true;

        model.Word = target;
        model.Meaning = _gameService.GetMeaning(target);

        HttpContext.Session.SetString("GameOver", "true");
    }

    // LOSE
    else if (guesses.Count >= 6)
    {
        model.IsGameOver = true;

        model.Word = target;
        model.Meaning = _gameService.GetMeaning(target);

        HttpContext.Session.SetString("GameOver", "true");
    }

    return View("Index", model);
}
}
