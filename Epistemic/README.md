# ∑ Epistemic — Learn. Code. Master.

A full **Blazor Server + ASP.NET Core** learning platform inspired by GeeksforGeeks, W3Schools, and Javatpoint — built with C#, Razor Components, and Bootstrap 5.

---

## 🚀 Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) — required
- Any IDE: Visual Studio 2022, VS Code (with C# extension), or Rider

### Run the App

```bash
# 1. Navigate to the project folder
cd Epistemic

# 2. Restore packages
dotnet restore

# 3. Run the development server
dotnet run

# 4. Open browser at:
#    https://localhost:5001
#    or http://localhost:5000
```

---

## 📁 Project Structure

```
Epistemic/
├── Components/
│   ├── App.razor                 # Root HTML shell
│   ├── Routes.razor              # Router setup
│   ├── Layout/
│   │   └── MainLayout.razor      # Navbar + Footer layout
│   ├── Pages/
│   │   ├── Home.razor            # Homepage (hero, cards, DSA, paths)
│   │   ├── Tutorials.razor       # All tutorials listing page
│   │   ├── Tutorial.razor        # Individual tutorial + article viewer
│   │   ├── Quiz.razor            # Interactive quiz with scoring
│   │   ├── Roadmap.razor         # Learning roadmaps + timeline
│   │   └── CheatSheet.razor      # Developer cheat sheets
│   └── Shared/                   # Shared components
├── Models/
│   └── Models.cs                 # All data models
├── Services/
│   ├── TutorialService.cs        # Tutorial data + logic
│   └── QuizService.cs            # Quiz data, progress, search
├── wwwroot/
│   ├── css/
│   │   ├── app.css               # Main stylesheet (dark theme)
│   │   └── animations.css        # Keyframes + transitions
│   └── js/
│       └── app.js                # JS interop + UI helpers
├── Program.cs                    # ASP.NET Core entry point
├── Epistemic.csproj              # .NET 8 project file
└── appsettings.json              # Configuration
```

---

## 🧩 Pages & Routes

| Route | Page | Description |
|-------|------|-------------|
| `/` | Home | Hero, language cards, featured tutorial, DSA, paths |
| `/tutorials` | Tutorials | Browse all categories with filtering |
| `/tutorial/{id}` | Tutorial | Category overview with topic list |
| `/tutorial/{id}/{topicId}` | Tutorial | Full article with sidebar & right rail |
| `/quiz` | Quiz | Interactive quiz with score tracking |
| `/quiz/{category}` | Quiz | Pre-filtered quiz by topic |
| `/roadmap` | Roadmap | Learning paths + developer timeline |
| `/cheatsheet` | CheatSheet | Quick reference cards + inline previews |

---

## 🎨 Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | **Blazor Server** (.NET 8) |
| Language | **C# 12** + Razor syntax |
| Styling | **Bootstrap 5.3** + custom CSS variables |
| Icons | Font Awesome 6.5 |
| Fonts | Sora (display) · IBM Plex Sans (body) · JetBrains Mono (code) |
| Interactivity | Blazor Server (SignalR) |
| JS Interop | Vanilla JS (`app.js`) |

---

## ✨ Features

- ✅ **6 Tutorial Categories** — Java, Python, C#, Blazor, ASP.NET, DSA
- ✅ **21 Quiz Questions** across all categories
- ✅ **Real-time progress tracking** per session
- ✅ **Interactive quiz** with live scoring, explanations, result breakdown
- ✅ **Search** across all topics and categories
- ✅ **Learning paths** with roadmap timeline
- ✅ **Cheat sheets** with code previews
- ✅ **Mark as Complete** with points system
- ✅ **Scroll progress bar** on all pages
- ✅ **Counter animations** on hero stats
- ✅ **Card reveal animations** on scroll
- ✅ **Sticky sidebar** with progress bar
- ✅ **Breadcrumb navigation**
- ✅ **Mobile responsive** (Bootstrap grid)
- ✅ **Dark theme** throughout with CSS variables

---

## 🔧 Customization

### Add a New Tutorial Category
In `Services/TutorialService.cs`, add a new `TutorialCategory` to `SeedCategories()`:

```csharp
new TutorialCategory {
    Id = "go", Name = "Go / Golang", Icon = "fa fa-code",
    IconColor = "#00add8",
    Description = "Concurrency, goroutines, channels, and web APIs",
    Difficulty = "Intermediate", TopicCount = 30, HourEstimate = 50,
    GradientClass = "grad-go",
    Topics = new List<TutorialTopic> { /* add topics */ }
}
```

### Add Quiz Questions
In `Services/QuizService.cs`, add to `SeedQuestions()`:

```csharp
new() {
    Id = 22, Category = "Go", CategoryId = "go", Difficulty = "Easy",
    Question = "Which keyword is used to declare a variable in Go?",
    Options = new() { "let", "var", "dim", "declare" },
    CorrectIndex = 1,
    Explanation = "In Go, 'var' declares a variable. Short syntax ':=' also works inside functions."
}
```

---

## 🤝 Contributing
1. Fork the repo
2. Create a feature branch: `git checkout -b feature/new-topic`
3. Commit your changes
4. Submit a pull request

---

## 📄 License
MIT License — Free to use, modify, and distribute.

---

**Built with ❤️ using Blazor Server + ASP.NET Core 8 + Bootstrap 5**
