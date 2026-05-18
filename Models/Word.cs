

namespace dotnetWebApp.Models;

public class Word
{
    public int Id { get; set; }

    public string Text { get; set; } = "";
    public string Meaning { get; set; } = "";

    // 👉 for your grouping logic (10 words per set)
    public int GroupNumber { get; set; }

    // 👉 differentiate playable words vs guess-only words
    public bool IsAnswer { get; set; }
}