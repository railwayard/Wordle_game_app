using dotnetWebApp.Models;

namespace dotnetWebApp.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        if (context.Words.Any())
            return; // DB already seeded

    var words = new List<Word>
    {
        // HARD ANSWER WORDS (50)

        new Word { Text = "vivid", Meaning = "bright intense", GroupNumber = 1, IsAnswer = true },
        new Word { Text = "cynic", Meaning = "critical thinker", GroupNumber = 1, IsAnswer = true },
        new Word { Text = "prism", Meaning = "light splitter", GroupNumber = 1, IsAnswer = true },
        new Word { Text = "abide", Meaning = "accept endure", GroupNumber = 1, IsAnswer = true },
        new Word { Text = "blunt", Meaning = "not sharp", GroupNumber = 1, IsAnswer = true },

        new Word { Text = "crisp", Meaning = "fresh firm", GroupNumber = 2, IsAnswer = true },
        new Word { Text = "dwell", Meaning = "live reside", GroupNumber = 2, IsAnswer = true },
        new Word { Text = "eager", Meaning = "keen excited", GroupNumber = 2, IsAnswer = true },
        new Word { Text = "faint", Meaning = "weak slight", GroupNumber = 2, IsAnswer = true },
        new Word { Text = "glide", Meaning = "smooth move", GroupNumber = 2, IsAnswer = true },

        new Word { Text = "knack", Meaning = "special skill", GroupNumber = 3, IsAnswer = true },
        new Word { Text = "latch", Meaning = "door fastener", GroupNumber = 3, IsAnswer = true },
        new Word { Text = "mirth", Meaning = "joyful laughter", GroupNumber = 3, IsAnswer = true },
        new Word { Text = "noble", Meaning = "honorable person", GroupNumber = 3, IsAnswer = true },
        new Word { Text = "overt", Meaning = "open obvious", GroupNumber = 3, IsAnswer = true },

        new Word { Text = "plush", Meaning = "luxurious soft", GroupNumber = 4, IsAnswer = true },
        new Word { Text = "quell", Meaning = "suppress fully", GroupNumber = 4, IsAnswer = true },
        new Word { Text = "rivet", Meaning = "hold attention", GroupNumber = 4, IsAnswer = true },
        new Word { Text = "stark", Meaning = "harsh plain", GroupNumber = 4, IsAnswer = true },
        new Word { Text = "trove", Meaning = "valuable collection", GroupNumber = 4, IsAnswer = true },

        new Word { Text = "udder", Meaning = "milk organ", GroupNumber = 5, IsAnswer = true },
        new Word { Text = "vigor", Meaning = "physical strength", GroupNumber = 5, IsAnswer = true },
        new Word { Text = "witty", Meaning = "clever funny", GroupNumber = 5, IsAnswer = true },
        new Word { Text = "xenon", Meaning = "chemical element", GroupNumber = 5, IsAnswer = true },
        new Word { Text = "yearn", Meaning = "deep desire", GroupNumber = 5, IsAnswer = true },

        new Word { Text = "zesty", Meaning = "full of flavor", GroupNumber = 6, IsAnswer = true },
        new Word { Text = "ardor", Meaning = "strong passion", GroupNumber = 6, IsAnswer = true },
        new Word { Text = "brisk", Meaning = "quick energetic", GroupNumber = 6, IsAnswer = true },
        new Word { Text = "clasp", Meaning = "grip tightly", GroupNumber = 6, IsAnswer = true },
        new Word { Text = "drift", Meaning = "move slowly", GroupNumber = 6, IsAnswer = true },

        new Word { Text = "elite", Meaning = "best group", GroupNumber = 7, IsAnswer = true },
        new Word { Text = "flair", Meaning = "natural talent", GroupNumber = 7, IsAnswer = true },
        new Word { Text = "grasp", Meaning = "understand fully", GroupNumber = 7, IsAnswer = true },
        new Word { Text = "haste", Meaning = "speed urgency", GroupNumber = 7, IsAnswer = true },
        new Word { Text = "ivory", Meaning = "white material", GroupNumber = 7, IsAnswer = true },

        new Word { Text = "jaunt", Meaning = "short journey", GroupNumber = 8, IsAnswer = true },
        new Word { Text = "kneel", Meaning = "rest on knees", GroupNumber = 8, IsAnswer = true },
        new Word { Text = "lumen", Meaning = "unit of light", GroupNumber = 8, IsAnswer = true },
        new Word { Text = "mango", Meaning = "tropical fruit", GroupNumber = 8, IsAnswer = true },
        new Word { Text = "nudge", Meaning = "push gently", GroupNumber = 8, IsAnswer = true },

        new Word { Text = "omega", Meaning = "final stage", GroupNumber = 9, IsAnswer = true },
        new Word { Text = "pique", Meaning = "stimulate interest", GroupNumber = 9, IsAnswer = true },
        new Word { Text = "quirk", Meaning = "odd behavior", GroupNumber = 9, IsAnswer = true },
        new Word { Text = "rouse", Meaning = "wake up", GroupNumber = 9, IsAnswer = true },
        new Word { Text = "smirk", Meaning = "self satisfied smile", GroupNumber = 9, IsAnswer = true },

        new Word { Text = "truce", Meaning = "temporary peace", GroupNumber = 10, IsAnswer = true },
        new Word { Text = "unify", Meaning = "bring together", GroupNumber = 10, IsAnswer = true },
        new Word { Text = "valor", Meaning = "great courage", GroupNumber = 10, IsAnswer = true },
        new Word { Text = "whirl", Meaning = "spin rapidly", GroupNumber = 10, IsAnswer = true },
        new Word { Text = "yacht", Meaning = "luxury boat", GroupNumber = 10, IsAnswer = true },

        // GUESS WORDS (50)

        new Word { Text = "about", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "other", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "which", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "there", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "apple", Meaning = "", GroupNumber = 0, IsAnswer = false },

        new Word { Text = "house", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "water", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "light", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "sound", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "green", Meaning = "", GroupNumber = 0, IsAnswer = false },

        new Word { Text = "table", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "chair", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "smile", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "bread", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "stone", Meaning = "", GroupNumber = 0, IsAnswer = false },

        new Word { Text = "clock", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "dream", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "heart", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "sweet", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "dance", Meaning = "", GroupNumber = 0, IsAnswer = false },

        new Word { Text = "flame", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "storm", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "plant", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "beach", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "world", Meaning = "", GroupNumber = 0, IsAnswer = false },

        new Word { Text = "music", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "radio", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "movie", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "piano", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "earth", Meaning = "", GroupNumber = 0, IsAnswer = false },

        new Word { Text = "river", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "cloud", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "sheep", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "horse", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "train", Meaning = "", GroupNumber = 0, IsAnswer = false },

        new Word { Text = "truck", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "grass", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "shirt", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "phone", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "crown", Meaning = "", GroupNumber = 0, IsAnswer = false },

        new Word { Text = "juice", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "spoon", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "purse", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "glass", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "angel", Meaning = "", GroupNumber = 0, IsAnswer = false },

        new Word { Text = "tiger", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "zebra", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "snake", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "eagle", Meaning = "", GroupNumber = 0, IsAnswer = false },
        new Word { Text = "camel", Meaning = "", GroupNumber = 0, IsAnswer = false }
    };

        context.Words.AddRange(words);
        context.SaveChanges();
    }
}