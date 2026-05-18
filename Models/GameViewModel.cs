namespace dotnetWebApp.Models;

public class GameViewModel
{
    public string CurrentGuess { get; set; } = "";

    public List<string> Guesses { get; set; } = new();

    public List<List<string>> Results { get; set; } = new();

    public bool IsWin { get; set; }

    public bool IsGameOver { get; set; }

    public string Word { get; set; } = "";

    public string Meaning { get; set; } = "";
}