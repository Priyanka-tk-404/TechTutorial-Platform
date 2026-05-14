using Epistemic.Models;

namespace Epistemic.Services;

// ─── Quiz Service ─────────────────────────────────────────────────────────────
public class QuizService
{
    private readonly List<QuizQuestion> _questions;
    public QuizService() => _questions = SeedQuestions();

    public List<QuizQuestion> GetAll() => _questions;
    public List<QuizQuestion> GetByCategory(string cat) =>
        cat == "all" ? _questions : _questions.Where(q => q.CategoryId == cat).ToList();
    public List<QuizQuestion> GetRandom(int count = 10) =>
        _questions.OrderBy(_ => Guid.NewGuid()).Take(count).ToList();
    public List<QuizQuestion> GetRandomByCategory(string catId, int count = 8) =>
        _questions.Where(q => q.CategoryId == catId)
                  .OrderBy(_ => Guid.NewGuid())
                  .Take(count)
                  .ToList();

    private List<QuizQuestion> SeedQuestions() => new()
    {
        // ── Java ──────────────────────────────────────────────────────────────
        new() { Id=1, Category="Java", CategoryId="java", Difficulty="Easy",
            Question="What is the entry point of a Java program?",
            Options=new(){"start()","public static void main(String[] args)","run()","init()"},
            CorrectIndex=1, Explanation="The JVM looks for public static void main(String[] args) to begin execution. The method must be exactly this signature." },
        new() { Id=2, Category="Java", CategoryId="java", Difficulty="Easy",
            Question="Which keyword is used to inherit a class in Java?",
            Options=new(){"implements","inherits","extends","using"},
            CorrectIndex=2, Explanation="'extends' creates a child class. 'implements' is for interfaces. Java supports single class inheritance only." },
        new() { Id=3, Category="Java", CategoryId="java", Difficulty="Medium",
            Question="What is the output of: System.out.println(10/3); ?",
            Options=new(){"3.33","3","3.0","Compilation Error"},
            CorrectIndex=1, Explanation="Integer division in Java truncates the decimal. 10/3 = 3 (not 3.33). Use 10.0/3 for a double result." },
        new() { Id=4, Category="Java", CategoryId="java", Difficulty="Medium",
            Question="Which Java collection does NOT allow duplicate elements?",
            Options=new(){"ArrayList","LinkedList","HashSet","Vector"},
            CorrectIndex=2, Explanation="HashSet stores unique elements using hashing. ArrayList, LinkedList, and Vector all allow duplicates." },
        new() { Id=5, Category="Java", CategoryId="java", Difficulty="Medium",
            Question="What does the 'final' keyword do to a variable?",
            Options=new(){"Makes it static","Makes it immutable (constant)","Makes it thread-safe","Deletes after use"},
            CorrectIndex=1, Explanation="A final variable can only be assigned once. For primitives, the value cannot change. For objects, the reference cannot change (but the object's state can)." },
        new() { Id=6, Category="Java", CategoryId="java", Difficulty="Hard",
            Question="Which Java 8 feature enables passing behavior as a method argument?",
            Options=new(){"Generics","Lambda Expressions","Annotations","Enums"},
            CorrectIndex=1, Explanation="Lambda expressions (n -> n*2) enable functional programming — passing behavior as data. Combined with Stream API, they enable declarative collection processing." },
        new() { Id=7, Category="Java", CategoryId="java", Difficulty="Hard",
            Question="What is the time complexity of HashMap.get() in the average case?",
            Options=new(){"O(n)","O(log n)","O(1)","O(n²)"},
            CorrectIndex=2, Explanation="HashMap uses hashing to map keys to buckets. In the average case (good hash distribution), get() is O(1). Worst case (all keys hash to same bucket) is O(n)." },
        new() { Id=8, Category="Java", CategoryId="java", Difficulty="Medium",
            Question="What is autoboxing in Java?",
            Options=new(){"Packing objects into arrays","Auto convert primitive to wrapper class","Synchronizing threads","Garbage collection process"},
            CorrectIndex=1, Explanation="Autoboxing is automatic conversion from primitive (int) to wrapper class (Integer). Unboxing is the reverse. Happens automatically when adding int to List<Integer>." },

        // ── C# ────────────────────────────────────────────────────────────────
        new() { Id=9, Category="C#", CategoryId="csharp", Difficulty="Easy",
            Question="What keyword makes a method asynchronous in C#?",
            Options=new(){"parallel","defer","async","thread"},
            CorrectIndex=2, Explanation="The 'async' modifier marks a method as asynchronous. Combined with 'await', it enables non-blocking I/O operations." },
        new() { Id=10, Category="C#", CategoryId="csharp", Difficulty="Easy",
            Question="What does LINQ stand for?",
            Options=new(){"Linked Integration Query","Language Integrated Query","Linear Index Query","Linked Index Queue"},
            CorrectIndex=1, Explanation="LINQ = Language Integrated Query. It lets you query any IEnumerable<T> — collections, databases, XML — with a consistent C# syntax." },
        new() { Id=11, Category="C#", CategoryId="csharp", Difficulty="Medium",
            Question="Which keyword prevents a class from being inherited?",
            Options=new(){"static","abstract","sealed","private"},
            CorrectIndex=2, Explanation="'sealed' prevents inheritance. Applied to methods, it prevents overriding. String class in .NET is sealed." },
        new() { Id=12, Category="C#", CategoryId="csharp", Difficulty="Medium",
            Question="What is the return type of an async method that returns nothing?",
            Options=new(){"void","Task","async","Action"},
            CorrectIndex=1, Explanation="Async methods should return Task (not void) so callers can await them and exceptions propagate properly. 'async void' is only acceptable for event handlers." },
        new() { Id=13, Category="C#", CategoryId="csharp", Difficulty="Medium",
            Question="What does the '??' operator do in C#?",
            Options=new(){"Ternary operator","Null-coalescing — returns right if left is null","Safe navigation","Pattern matching"},
            CorrectIndex=1, Explanation="?? is the null-coalescing operator. 'x ?? y' returns x if x is not null, otherwise returns y. '??=' assigns only if left side is null." },
        new() { Id=14, Category="C#", CategoryId="csharp", Difficulty="Hard",
            Question="What is the difference between 'ref' and 'out' parameters in C#?",
            Options=new(){"No difference","ref must be initialized before passing; out must be assigned inside method","out must be initialized; ref must be assigned inside","Both require initialization"},
            CorrectIndex=1, Explanation="ref: variable must be initialized before passing. out: variable doesn't need to be initialized but the method MUST assign it before returning. Both pass by reference." },

        // ── Blazor ────────────────────────────────────────────────────────────
        new() { Id=15, Category="Blazor", CategoryId="blazor", Difficulty="Easy",
            Question="Which directive sets the URL route for a Blazor component?",
            Options=new(){"@using","@inject","@page","@route"},
            CorrectIndex=2, Explanation="@page \"/path\" sets the URL route. A component can have multiple @page directives for multiple routes." },
        new() { Id=16, Category="Blazor", CategoryId="blazor", Difficulty="Easy",
            Question="Blazor WebAssembly runs C# in the browser using:",
            Options=new(){"Node.js","Silverlight","WebAssembly (WASM)","ActiveX"},
            CorrectIndex=2, Explanation="Blazor WASM compiles .NET to WebAssembly bytecode that runs natively in the browser sandbox — no plugins, no JavaScript runtime needed." },
        new() { Id=17, Category="Blazor", CategoryId="blazor", Difficulty="Medium",
            Question="Which attribute marks a component property as a parameter?",
            Options=new(){"[Inject]","[Parameter]","[Route]","[Prop]"},
            CorrectIndex=1, Explanation="[Parameter] marks a public property to receive data from a parent component. [CascadingParameter] receives values passed down through the component tree." },
        new() { Id=18, Category="Blazor", CategoryId="blazor", Difficulty="Medium",
            Question="Which lifecycle method is best for initial async data fetching?",
            Options=new(){"OnAfterRender","OnParametersSet","OnInitializedAsync","Dispose"},
            CorrectIndex=2, Explanation="OnInitializedAsync runs once when the component first initializes. It's awaitable and ideal for API calls. OnAfterRender is for JS interop after DOM is ready." },
        new() { Id=19, Category="Blazor", CategoryId="blazor", Difficulty="Hard",
            Question="How do you call a JavaScript function from C# in Blazor?",
            Options=new(){"JS.Run()","JavaScript.Call()","JSRuntime.InvokeVoidAsync()","Interop.Execute()"},
            CorrectIndex=2, Explanation="IJSRuntime.InvokeVoidAsync('funcName', args) calls a JS function from C#. Use InvokeAsync<T> when the JS function returns a value." },
        new() { Id=20, Category="Blazor", CategoryId="blazor", Difficulty="Hard",
            Question="What is the difference between Blazor Server and Blazor WebAssembly?",
            Options=new(){"No difference","Server: C# runs on server via SignalR. WASM: C# compiled to WebAssembly, runs in browser","WASM: needs server. Server: runs offline","Server is faster always"},
            CorrectIndex=1, Explanation="Blazor Server: UI events go to server via SignalR WebSocket, server processes and sends DOM diffs back. Blazor WASM: .NET runs entirely in browser — can work offline after initial download." },

        // ── Python ────────────────────────────────────────────────────────────
        new() { Id=21, Category="Python", CategoryId="python", Difficulty="Easy",
            Question="What is the output of type(3/2) in Python 3?",
            Options=new(){"int","double","float","decimal"},
            CorrectIndex=2, Explanation="In Python 3, '/' always produces float. 3/2 = 1.5. Use '//' for floor division: 3//2 = 1 (int)." },
        new() { Id=22, Category="Python", CategoryId="python", Difficulty="Easy",
            Question="Which keyword defines a function in Python?",
            Options=new(){"function","func","define","def"},
            CorrectIndex=3, Explanation="'def' keyword defines a function. Python uses indentation (not braces) for blocks. 'lambda' defines anonymous single-expression functions." },
        new() { Id=23, Category="Python", CategoryId="python", Difficulty="Medium",
            Question="What does 'self' represent in a Python class method?",
            Options=new(){"The class itself","The parent class","The current instance","A static reference"},
            CorrectIndex=2, Explanation="'self' is the first parameter of instance methods and refers to the calling object. It's equivalent to 'this' in Java/C#. The name 'self' is a convention, not a keyword." },
        new() { Id=24, Category="Python", CategoryId="python", Difficulty="Medium",
            Question="What is a Python list comprehension?",
            Options=new(){"Importing a list library","Compact syntax to create lists from iterables","A built-in list method","A sorted list"},
            CorrectIndex=1, Explanation="[x*2 for x in range(5)] creates [0,2,4,6,8]. Can include conditions: [x for x in range(10) if x%2==0]. More Pythonic and often faster than loops." },

        // ── DSA ───────────────────────────────────────────────────────────────
        new() { Id=25, Category="DSA", CategoryId="dsa", Difficulty="Easy",
            Question="What is the time complexity of Binary Search?",
            Options=new(){"O(n)","O(n²)","O(log n)","O(1)"},
            CorrectIndex=2, Explanation="Binary search halves the search space each step. For n=1M elements, it takes only ~20 comparisons. Requires sorted array." },
        new() { Id=26, Category="DSA", CategoryId="dsa", Difficulty="Easy",
            Question="Which data structure uses LIFO (Last In First Out)?",
            Options=new(){"Queue","Stack","Linked List","Heap"},
            CorrectIndex=1, Explanation="Stack = LIFO. Push adds to top, Pop removes from top. Used in: function call stack, undo/redo, expression parsing, DFS traversal." },
        new() { Id=27, Category="DSA", CategoryId="dsa", Difficulty="Medium",
            Question="What is the worst-case time complexity of QuickSort?",
            Options=new(){"O(n log n)","O(n)","O(n²)","O(log n)"},
            CorrectIndex=2, Explanation="QuickSort worst case O(n²) occurs when the pivot is always the smallest or largest element (e.g., already sorted array with first-element pivot). Average case is O(n log n)." },
        new() { Id=28, Category="DSA", CategoryId="dsa", Difficulty="Medium",
            Question="What is the space complexity of Merge Sort?",
            Options=new(){"O(1)","O(log n)","O(n)","O(n log n)"},
            CorrectIndex=2, Explanation="Merge Sort requires O(n) extra space for the temporary arrays used during merging. This is its main disadvantage vs QuickSort which sorts in-place (O(log n) stack space)." },
        new() { Id=29, Category="DSA", CategoryId="dsa", Difficulty="Hard",
            Question="Which algorithm finds the shortest path in a weighted graph?",
            Options=new(){"DFS","BFS","Dijkstra's Algorithm","Kruskal's Algorithm"},
            CorrectIndex=2, Explanation="Dijkstra's finds shortest paths from source to all vertices in O((V+E) log V) using a min-heap priority queue. BFS finds shortest path in unweighted graphs only." },
        new() { Id=30, Category="DSA", CategoryId="dsa", Difficulty="Hard",
            Question="In DP, what two properties must a problem have?",
            Options=new(){"Greedy choice + local optimum","Optimal substructure + overlapping subproblems","Divide and conquer + recursion","Memoization + tabulation"},
            CorrectIndex=1, Explanation="Optimal substructure: optimal solution contains optimal solutions to subproblems. Overlapping subproblems: same subproblems are solved multiple times. Both are needed for DP to apply." },

        // ── ASP.NET ───────────────────────────────────────────────────────────
        new() { Id=31, Category="ASP.NET", CategoryId="aspnet", Difficulty="Easy",
            Question="What does MVC stand for in ASP.NET MVC?",
            Options=new(){"Model View Controller","Multiple View Components","Managed Virtual Container","Module View Constructor"},
            CorrectIndex=0, Explanation="MVC = Model (data/logic), View (UI template), Controller (handles requests, calls model, returns view). This separation of concerns makes apps testable and maintainable." },
        new() { Id=32, Category="ASP.NET", CategoryId="aspnet", Difficulty="Medium",
            Question="What is middleware in ASP.NET Core?",
            Options=new(){"A database layer","Components assembled in a pipeline to handle HTTP requests","A UI framework","A testing tool"},
            CorrectIndex=1, Explanation="Middleware are components that process HTTP requests/responses in sequence. Each can short-circuit or call next(). Examples: Authentication, CORS, Static Files, Routing." },
        new() { Id=33, Category="ASP.NET", CategoryId="aspnet", Difficulty="Medium",
            Question="What attribute makes a class an API controller in ASP.NET Core?",
            Options=new(){"[Controller]","[Route]","[ApiController]","[HttpGet]"},
            CorrectIndex=2, Explanation="[ApiController] enables API-specific behaviors: automatic model validation, binding source inference, problem details responses. Combined with ControllerBase (not Controller which adds view support)." },
    };
}

// ─── Progress Service (Reactive with Events) ──────────────────────────────────
public class ProgressService
{
    private UserProgress _progress = new();

    // Event fired whenever progress changes — Blazor components subscribe to this
    public event Action? OnProgressChanged;

    public UserProgress GetProgress() => _progress;

    public void MarkComplete(string topicId)
    {
        if (!_progress.CompletedTopics.Contains(topicId))
        {
            _progress.CompletedTopics.Add(topicId);
            _progress.TotalPoints += 10;
            _progress.Streak++;
            OnProgressChanged?.Invoke(); // ← triggers UI re-render in all subscribers
        }
    }

    public void UnmarkComplete(string topicId)
    {
        if (_progress.CompletedTopics.Contains(topicId))
        {
            _progress.CompletedTopics.Remove(topicId);
            _progress.TotalPoints = Math.Max(0, _progress.TotalPoints - 10);
            OnProgressChanged?.Invoke();
        }
    }

    public bool IsComplete(string topicId) =>
        _progress.CompletedTopics.Contains(topicId);

    public void RecordQuiz(int correct, int total)
    {
        _progress.QuizzesTaken++;
        _progress.TotalPoints += correct * 5;
        OnProgressChanged?.Invoke();
    }

    public int GetCategoryProgress(string catId, int totalTopics)
    {
        if (totalTopics == 0) return 0;
        var completed = _progress.CompletedTopics
            .Count(t => t.StartsWith(catId + "/"));
        return (int)((double)completed / totalTopics * 100);
    }

    public int GetCompletedCount(string catId) =>
        _progress.CompletedTopics.Count(t => t.StartsWith(catId + "/"));
}

// ─── Search Service ───────────────────────────────────────────────────────────
public class SearchService
{
    private readonly TutorialService _tutorials;

    public SearchService(TutorialService tutorials) => _tutorials = tutorials;

    public List<Epistemic.Models.SearchResult> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            return new();

        query = query.ToLower().Trim();
        var results = new List<Epistemic.Models.SearchResult>();

        foreach (var cat in _tutorials.GetAllCategories())
        {
            // Match category name or description
            if (cat.Name.ToLower().Contains(query) ||
                cat.Description.ToLower().Contains(query))
            {
                results.Add(new()
                {
                    Title    = cat.Name,
                    CategoryId = cat.Id,
                    TopicId  = "",
                    Snippet  = cat.Description,
                    Type     = "category"
                });
            }

            // Match individual topics
            foreach (var topic in cat.Topics)
            {
                if (topic.Title.ToLower().Contains(query))
                {
                    results.Add(new()
                    {
                        Title      = topic.Title,
                        CategoryId = cat.Id,
                        TopicId    = topic.Id,
                        Snippet    = $"{cat.Name} · {topic.Difficulty} · {topic.ReadMinutes} min",
                        Type       = "topic"
                    });
                }
            }
        }

        return results.Take(8).ToList();
    }
}
