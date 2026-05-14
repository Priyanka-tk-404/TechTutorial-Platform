namespace Epistemic.Models;

// ─── Tutorial Models ───────────────────────────────────────────
public class TutorialCategory
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public string IconColor { get; set; } = "";
    public string Description { get; set; } = "";
    public string Difficulty { get; set; } = "Beginner";
    public int TopicCount { get; set; }
    public int HourEstimate { get; set; }
    public List<TutorialTopic> Topics { get; set; } = new();
    public string GradientClass { get; set; } = "";
}

public class TutorialTopic
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string CategoryId { get; set; } = "";
    public string Difficulty { get; set; } = "Basic";
    public int ReadMinutes { get; set; } = 5;
    public double Rating { get; set; } = 4.8;
    public int Views { get; set; }
    public List<ContentSection> Sections { get; set; } = new();
    public List<CodeExample> Examples { get; set; } = new();
    public string? PrevTopicId { get; set; }
    public string? NextTopicId { get; set; }
}

public class ContentSection
{
    public string Type { get; set; } = "paragraph"; // paragraph | heading | note | table | code | diagram
    public string Content { get; set; } = "";
    public string? NoteType { get; set; } // info | success | warning
    public List<string[]>? TableHeaders { get; set; }
    public List<List<string>>? TableRows { get; set; }
}

public class CodeExample
{
    public string Title { get; set; } = "";
    public string Language { get; set; } = "csharp";
    public string Code { get; set; } = "";
    public string? Output { get; set; }
    public string? Explanation { get; set; }
}

// ─── Quiz Models ────────────────────────────────────────────────
public class QuizQuestion
{
    public int Id { get; set; }
    public string Category { get; set; } = "";
    public string CategoryId { get; set; } = "";
    public string Question { get; set; } = "";
    public List<string> Options { get; set; } = new();
    public int CorrectIndex { get; set; }
    public string Explanation { get; set; } = "";
    public string Difficulty { get; set; } = "Medium";
}

public class QuizResult
{
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public double Percentage => TotalQuestions > 0 ? (double)CorrectAnswers / TotalQuestions * 100 : 0;
    public string Grade => Percentage >= 90 ? "A+" : Percentage >= 80 ? "A" :
                           Percentage >= 70 ? "B" : Percentage >= 60 ? "C" : "F";
    public string Message => Percentage >= 80 ? "Excellent! 🎉" : Percentage >= 60 ? "Good Job! 👍" : "Keep Practicing! 💪";
}

// ─── Progress Models ────────────────────────────────────────────
public class UserProgress
{
    public List<string> CompletedTopics { get; set; } = new();
    public Dictionary<string, int> CategoryProgress { get; set; } = new();
    public int TotalPoints { get; set; }
    public int QuizzesTaken { get; set; }
    public int Streak { get; set; }
}

// ─── Search Models ──────────────────────────────────────────────
public class SearchResult
{
    public string Title { get; set; } = "";
    public string CategoryId { get; set; } = "";
    public string TopicId { get; set; } = "";
    public string Snippet { get; set; } = "";
    public string Type { get; set; } = "topic"; // topic | quiz
}

// ─── Learning Path ──────────────────────────────────────────────
public class LearningPath
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Color { get; set; } = "";
    public int Modules { get; set; }
    public int Hours { get; set; }
    public List<string> Steps { get; set; } = new();
    public string Difficulty { get; set; } = "Intermediate";
}
