using dotnetWebApp.Data;
using dotnetWebApp.Models;

namespace dotnetWebApp.Services;

public class GameService
{
    private readonly AppDbContext _context;

    public GameService(AppDbContext context)
    {
        _context = context;
    }

    // public Word GetRandomWord()
    // {
    //     return _context.Words
    //         .Where(w => w.IsAnswer)
    //         .OrderBy(x => Guid.NewGuid())
    //         .First();
    // }
        public Word GetRandomWord()
    {
        var words = _context.Words
            .Where(w => w.IsAnswer)
            .ToList();

        var random = new Random();

        return words[random.Next(words.Count)];
    }

    public Word GetDailyWord()
    {
        int day = DateTime.UtcNow.DayOfYear;
        int group = (day % 50) + 1;

        var words = _context.Words
            .Where(w => w.GroupNumber == group && w.IsAnswer)
            .OrderBy(w => w.Id)
            .ToList();

        if (!words.Any())
            return GetRandomWord();

        return words[day % words.Count];
    }

    public List<string> CheckGuess(string guess, string target)
    {
        var result = new List<string>();

        for (int i = 0; i < 5; i++)
        {
            if (guess[i] == target[i])
                result.Add("green");
            else if (target.Contains(guess[i]))
                result.Add("yellow");
            else
                result.Add("gray");
        }

        return result;
    }

    public string GetMeaning(string word)
    {
        return _context.Words
            .FirstOrDefault(w => w.Text == word)?.Meaning ?? "";
    }
}