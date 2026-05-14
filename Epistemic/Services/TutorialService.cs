using Epistemic.Models;

namespace Epistemic.Services;

public class TutorialService
{
    private readonly List<TutorialCategory> _categories;
    private readonly List<LearningPath> _paths;

    public TutorialService()
    {
        _categories = SeedCategories();
        _paths = SeedPaths();
    }

    public List<TutorialCategory> GetAllCategories() => _categories;
    public TutorialCategory? GetCategory(string id) =>
        _categories.FirstOrDefault(c => c.Id == id);
    public TutorialTopic? GetTopic(string catId, string topicId) =>
        _categories.FirstOrDefault(c => c.Id == catId)
                   ?.Topics.FirstOrDefault(t => t.Id == topicId);
    public List<LearningPath> GetPaths() => _paths;

    // ─── SEED DATA ────────────────────────────────────────────────────────────
    private List<TutorialCategory> SeedCategories() => new()
    {
        // ══════════════ JAVA ══════════════════════════════════════════════════
        new TutorialCategory
        {
            Id = "java", Name = "Java", Icon = "fab fa-java", IconColor = "#f59e0b",
            Description = "OOP, Collections, Streams, Spring Boot, JVM internals",
            Difficulty = "Beginner", TopicCount = 8, HourEstimate = 70,
            GradientClass = "grad-java",
            Topics = new List<TutorialTopic>
            {
                new()
                {
                    Id = "introduction", Title = "Introduction to Java",
                    CategoryId = "java", Difficulty = "Basic",
                    ReadMinutes = 10, Rating = 4.9, Views = 210000,
                    NextTopicId = "syntax",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Java is a high-level, class-based, object-oriented programming language. Its core principle — 'Write Once, Run Anywhere' (WORA) — means compiled bytecode runs on any platform with a JVM." },
                        new() { Type="paragraph", Content="Java was created by James Gosling at Sun Microsystems in 1995. Today it powers Android development, enterprise backends, big data tools (Hadoop/Spark), and web servers. It consistently ranks in the top 3 most-used languages worldwide." },
                        new() { Type="heading", Content="Key Features of Java" },
                        new() { Type="paragraph", Content="• Platform Independent — Compiles to bytecode, runs on any JVM\n• Object-Oriented — Everything is a class or object\n• Strongly Typed — Types declared explicitly; fewer runtime bugs\n• Automatic Memory Management — Garbage Collector handles deallocation\n• Multithreaded — Built-in thread support via java.util.concurrent\n• Rich Standard Library — Thousands of built-in APIs (java.*)" },
                        new() { Type="image", NoteType="java-visual", Content="fab fa-java",
                            TableHeaders = new() { new[]{"How Java Code Runs: .java → javac compiler → .class bytecode → JVM → Output"} } },
                        new() { Type="heading", Content="Java Program Structure" },
                        new() { Type="diagram",
                            TableRows = new()
                            {
                                new(){"Package Declaration (optional)"},
                                new(){"→"},
                                new(){"Import Statements"},
                                new(){"→"},
                                new(){"*Class Definition"},
                                new(){"→"},
                                new(){"main() Method — Entry Point"},
                                new(){"→"},
                                new(){"Statements & Expressions"},
                            }
                        },
                        new() { Type="heading", Content="Java Data Types" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Type","Size","Range","Default","Example"} },
                            TableRows = new()
                            {
                                new(){"byte","1 byte","-128 to 127","0","byte b = 100;"},
                                new(){"short","2 bytes","-32,768 to 32,767","0","short s = 1000;"},
                                new(){"int","4 bytes","~±2.1 billion","0","int i = 42;"},
                                new(){"long","8 bytes","~±9.2 quintillion","0L","long l = 9999L;"},
                                new(){"float","4 bytes","7 decimal digits","0.0f","float f = 3.14f;"},
                                new(){"double","8 bytes","15 decimal digits","0.0d","double d = 3.14;"},
                                new(){"char","2 bytes","Unicode (0-65535)","'\\u0000'","char c = 'A';"},
                                new(){"boolean","1 bit","true / false","false","boolean ok = true;"},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="String is not a primitive — it's a class (java.lang.String). Strings in Java are immutable: once created, their value cannot change. Use StringBuilder for concatenation in loops." },
                    },
                    Examples = new()
                    {
                        new() { Title="HelloWorld.java", Language="java",
                            Code="public class HelloWorld {\n    // Main method — JVM entry point\n    public static void main(String[] args) {\n        String name = \"Epistemic\";\n        int year = 2025;\n        double version = 1.0;\n\n        // String interpolation using concatenation\n        System.out.println(\"Welcome to \" + name + \"!\");\n        System.out.printf(\"Version %.1f | Year %d%n\", version, year);\n\n        // Variables and types\n        boolean isAwesome = true;\n        System.out.println(\"Is awesome: \" + isAwesome);\n    }\n}",
                            Output="Welcome to Epistemic!\nVersion 1.0 | Year 2025\nIs awesome: true",
                            Explanation="public class must match the filename. main() is the JVM entry point. System.out.println() prints with newline. printf() uses format specifiers: %s=string, %d=integer, %.1f=1-decimal float." }
                    }
                },
                new()
                {
                    Id = "syntax", Title = "Java Syntax & Control Flow",
                    CategoryId = "java", Difficulty = "Basic",
                    ReadMinutes = 12, Rating = 4.8, Views = 185000,
                    PrevTopicId = "introduction", NextTopicId = "oop",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Java's syntax is strict and C-based. All statements end with semicolons. Code blocks use curly braces {}. Java is case-sensitive — 'Main' and 'main' are different identifiers." },
                        new() { Type="heading", Content="Variables & Constants" },
                        new() { Type="paragraph", Content="Variables store data. Constants use the 'final' keyword. Java uses camelCase for variable names and UPPER_SNAKE_CASE for constants." },
                        new() { Type="heading", Content="Operators" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Category","Operators","Example"} },
                            TableRows = new()
                            {
                                new(){"Arithmetic","+ - * / % ++ --","int x = 10 % 3; // 1"},
                                new(){"Assignment","= += -= *= /=","x += 5; // x = x + 5"},
                                new(){"Comparison","== != > < >= <=","x == 10 // true/false"},
                                new(){"Logical","&& || !","x>0 && x<100"},
                                new(){"Bitwise","& | ^ ~ << >>","x & 0xFF"},
                                new(){"Ternary","? :","int max = a>b ? a : b"},
                            }
                        },
                        new() { Type="heading", Content="Control Flow" },
                        new() { Type="diagram",
                            TableRows = new()
                            {
                                new(){"if / else if / else","→","switch / case","→","for loop"},
                                new(){"→"},
                                new(){"while loop","→","do-while loop","→","break / continue"},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="Enhanced for-loop (for-each): 'for (String s : list)' iterates all elements without an index. It's cleaner and less error-prone than the traditional for loop when you don't need the index." },
                    },
                    Examples = new()
                    {
                        new() { Title="Control Flow Examples", Language="java",
                            Code="public class ControlFlow {\n    public static void main(String[] args) {\n        // if-else\n        int score = 85;\n        String grade;\n        if      (score >= 90) grade = \"A\";\n        else if (score >= 80) grade = \"B\";\n        else if (score >= 70) grade = \"C\";\n        else                  grade = \"F\";\n        System.out.println(\"Grade: \" + grade); // B\n\n        // Switch expression (Java 14+)\n        int day = 3;\n        String dayName = switch (day) {\n            case 1 -> \"Monday\";\n            case 2 -> \"Tuesday\";\n            case 3 -> \"Wednesday\";\n            default -> \"Other\";\n        };\n        System.out.println(dayName); // Wednesday\n\n        // Enhanced for loop\n        int[] nums = {1, 2, 3, 4, 5};\n        int sum = 0;\n        for (int n : nums) sum += n;\n        System.out.println(\"Sum: \" + sum); // 15\n\n        // While with break\n        int i = 0;\n        while (true) {\n            if (i++ >= 3) break;\n        }\n        System.out.println(\"i = \" + i); // 4\n    }\n}",
                            Output="Grade: B\nWednesday\nSum: 15\ni = 4",
                            Explanation="Switch expressions (Java 14+) are cleaner than old switch statements — no fall-through, no break needed. The -> arrow syntax returns a value directly." }
                    }
                },
                new()
                {
                    Id = "oop", Title = "Object-Oriented Programming (OOP)",
                    CategoryId = "java", Difficulty = "Intermediate",
                    ReadMinutes = 16, Rating = 4.9, Views = 320000,
                    PrevTopicId = "syntax", NextTopicId = "inheritance",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="OOP organises code around objects (data + behavior) rather than functions. Java's OOP rests on 4 pillars: Encapsulation, Inheritance, Polymorphism, and Abstraction." },
                        new() { Type="image", NoteType="java-visual", Content="fa fa-cubes",
                            TableHeaders = new() { new[]{"The 4 Pillars of OOP: Encapsulation · Inheritance · Polymorphism · Abstraction"} } },
                        new() { Type="heading", Content="The 4 Pillars Explained" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Pillar","Meaning","Java Mechanism","Example"} },
                            TableRows = new()
                            {
                                new(){"Encapsulation","Bundle data + methods; hide internals","private fields + getters/setters","private int age;"},
                                new(){"Inheritance","Child class reuses parent code","extends keyword","class Dog extends Animal"},
                                new(){"Polymorphism","One interface, many implementations","@Override, interfaces","animal.speak() → Woof/Meow"},
                                new(){"Abstraction","Hide complexity, expose essentials","abstract class, interface","List<T> hides ArrayList internals"},
                            }
                        },
                        new() { Type="heading", Content="Class vs Object" },
                        new() { Type="paragraph", Content="A CLASS is a blueprint/template. An OBJECT is an instance created from that blueprint. You can have one class and create thousands of objects from it. Each object has its own state (field values) but shares the class's methods." },
                        new() { Type="note", NoteType="success", Content="Best Practice: Keep fields private (encapsulation), provide public getters/setters. Name classes with PascalCase (BankAccount), methods with camelCase (getBalance), constants with UPPER_SNAKE_CASE (MAX_BALANCE)." },
                    },
                    Examples = new()
                    {
                        new() { Title="BankAccount.java — Full OOP Example", Language="java",
                            Code="public class BankAccount {\n    // Encapsulation — private fields\n    private final String accountId;\n    private String owner;\n    private double balance;\n    private static int totalAccounts = 0; // class-level\n\n    // Constructor\n    public BankAccount(String owner, double initialBalance) {\n        this.accountId = \"ACC-\" + (++totalAccounts);\n        this.owner = owner;\n        this.balance = initialBalance;\n    }\n\n    // Methods\n    public void deposit(double amount) {\n        if (amount <= 0) throw new IllegalArgumentException(\"Amount must be > 0\");\n        this.balance += amount;\n        System.out.printf(\"Deposited £%.2f | Balance: £%.2f%n\", amount, balance);\n    }\n\n    public void withdraw(double amount) {\n        if (amount > balance) throw new IllegalStateException(\"Insufficient funds\");\n        this.balance -= amount;\n        System.out.printf(\"Withdrew £%.2f | Balance: £%.2f%n\", amount, balance);\n    }\n\n    // Getters (no setters for accountId — immutable)\n    public String getAccountId() { return accountId; }\n    public double getBalance()   { return balance; }\n    public static int getTotalAccounts() { return totalAccounts; }\n\n    @Override\n    public String toString() {\n        return String.format(\"BankAccount[%s, owner=%s, balance=£%.2f]\",\n                            accountId, owner, balance);\n    }\n\n    public static void main(String[] args) {\n        BankAccount acc1 = new BankAccount(\"Alice\", 1000.00);\n        BankAccount acc2 = new BankAccount(\"Bob\",   500.00);\n\n        acc1.deposit(250.50);\n        acc1.withdraw(100.00);\n        System.out.println(acc1);\n        System.out.println(\"Total accounts: \" + BankAccount.getTotalAccounts());\n    }\n}",
                            Output="Deposited £250.50 | Balance: £1250.50\nWithdrew £100.00 | Balance: £1150.50\nBankAccount[ACC-1, owner=Alice, balance=£1150.50]\nTotal accounts: 2",
                            Explanation="private fields enforce encapsulation. static fields/methods belong to the class, not instances. @Override toString() gives meaningful output. The constructor uses 'this.' to distinguish fields from parameters." }
                    }
                },
                RichContentLibrary.JavaInheritance(),
                new()
                {
                    Id = "collections", Title = "Java Collections Framework",
                    CategoryId = "java", Difficulty = "Intermediate",
                    ReadMinutes = 18, Rating = 4.8, Views = 270000,
                    PrevTopicId = "inheritance", NextTopicId = "streams",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="The Java Collections Framework (JCF) provides ready-made data structures and algorithms. The key interfaces are: Collection, List, Set, Map, Queue, and Deque." },
                        new() { Type="image", NoteType="java-visual", Content="fa fa-sitemap",
                            TableHeaders = new() { new[]{"Collections Hierarchy: Iterable → Collection → List/Set/Queue; Map is separate"} } },
                        new() { Type="heading", Content="Choosing the Right Collection" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Interface","Class","Duplicates","Ordered","Sorted","Best For"} },
                            TableRows = new()
                            {
                                new(){"List","ArrayList","Yes","Yes (index)","No","Random access, resizable array"},
                                new(){"List","LinkedList","Yes","Yes","No","Frequent insert/delete at ends"},
                                new(){"Set","HashSet","No","No","No","Fast membership check O(1)"},
                                new(){"Set","TreeSet","No","Yes","Yes","Sorted unique elements"},
                                new(){"Set","LinkedHashSet","No","Insertion","No","Unique + insertion order"},
                                new(){"Map","HashMap","Keys: No","No","No","Key-value lookup O(1)"},
                                new(){"Map","TreeMap","Keys: No","Yes","Yes","Sorted key-value pairs"},
                                new(){"Queue","PriorityQueue","Yes","Priority","Yes","Min/max heap operations"},
                                new(){"Deque","ArrayDeque","Yes","Yes","No","Stack and queue operations"},
                            }
                        },
                        new() { Type="note", NoteType="warning", Content="Always use interface types on the left: 'List<String> list = new ArrayList<>()' not 'ArrayList<String> list = ...'. This makes it easy to swap implementations without changing code that uses the variable." },
                    },
                    Examples = new()
                    {
                        new() { Title="Collections Comprehensive Demo", Language="java",
                            Code="import java.util.*;\nimport java.util.stream.*;\n\npublic class CollectionDemo {\n    public static void main(String[] args) {\n        // ── List: ordered, allows duplicates ──\n        List<String> languages = new ArrayList<>(List.of(\"Java\", \"Python\", \"C#\", \"Java\"));\n        languages.add(\"Go\");\n        languages.remove(\"Go\");\n        System.out.println(\"List: \" + languages);\n        System.out.println(\"Contains Java: \" + languages.contains(\"Java\"));\n\n        // ── Set: no duplicates ──\n        Set<String> unique = new LinkedHashSet<>(languages);\n        System.out.println(\"Set (unique): \" + unique);\n\n        // ── Map: key→value ──\n        Map<String, Integer> scores = new HashMap<>();\n        scores.put(\"Alice\", 95);\n        scores.put(\"Bob\",   87);\n        scores.put(\"Carol\", 92);\n        scores.putIfAbsent(\"Alice\", 100); // won't overwrite\n        System.out.println(\"Alice's score: \" + scores.get(\"Alice\"));\n        scores.forEach((name, score) ->\n            System.out.printf(\"  %s → %d%n\", name, score));\n\n        // ── PriorityQueue: min-heap ──\n        PriorityQueue<Integer> pq = new PriorityQueue<>();\n        pq.addAll(List.of(5, 1, 3, 2, 4));\n        while (!pq.isEmpty()) System.out.print(pq.poll() + \" \");\n        System.out.println();\n    }\n}",
                            Output="List: [Java, Python, C#, Java]\nContains Java: true\nSet (unique): [Java, Python, C#]\nAlice's score: 95\n  Alice → 95\n  Bob → 87\n  Carol → 92\n1 2 3 4 5",
                            Explanation="List.of() creates an immutable list — wrap in new ArrayList<>() to make it mutable. putIfAbsent() is safer than put() when you don't want to overwrite. PriorityQueue always polls the smallest element (min-heap by default)." }
                    }
                },
                RichContentLibrary.JavaStreams(),
                new()
                {
                    Id = "exceptions", Title = "Exception Handling",
                    CategoryId = "java", Difficulty = "Intermediate",
                    ReadMinutes = 12, Rating = 4.7, Views = 198000,
                    PrevTopicId = "streams", NextTopicId = "generics",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="An exception is an event that disrupts normal program flow. Java uses a try-catch-finally mechanism. Exceptions are objects — all inherit from java.lang.Throwable." },
                        new() { Type="heading", Content="Exception Hierarchy" },
                        new() { Type="diagram",
                            TableRows = new()
                            {
                                new(){"*Throwable"},
                                new(){"→"},
                                new(){"Error (JVM errors — don't catch)","→","Exception (your code)"},
                                new(){"→"},
                                new(){"RuntimeException (Unchecked)","→","Checked Exceptions"},
                            }
                        },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Type","Must catch/declare?","Examples"} },
                            TableRows = new()
                            {
                                new(){"Checked","Yes — compile error if not","IOException, SQLException, ClassNotFoundException"},
                                new(){"Unchecked (Runtime)","No","NullPointerException, ArrayIndexOutOfBoundsException, IllegalArgumentException"},
                                new(){"Error","No — don't catch these","OutOfMemoryError, StackOverflowError"},
                            }
                        },
                        new() { Type="note", NoteType="warning", Content="Never catch Exception or Throwable generically in production code — you'll swallow errors silently. Always catch the most specific exception type possible. Use multi-catch (| operator) when handling different exceptions the same way." },
                    },
                    Examples = new()
                    {
                        new() { Title="Exception Handling Best Practices", Language="java",
                            Code="import java.io.*;\nimport java.util.*;\n\npublic class ExceptionDemo {\n    // Custom checked exception\n    static class InsufficientFundsException extends Exception {\n        private final double shortage;\n        InsufficientFundsException(double shortage) {\n            super(String.format(\"Short by £%.2f\", shortage));\n            this.shortage = shortage;\n        }\n        double getShortage() { return shortage; }\n    }\n\n    static double withdraw(double balance, double amount)\n            throws InsufficientFundsException {\n        if (amount <= 0)  throw new IllegalArgumentException(\"Amount must be positive\");\n        if (amount > balance) throw new InsufficientFundsException(amount - balance);\n        return balance - amount;\n    }\n\n    public static void main(String[] args) {\n        // try-catch-finally\n        try {\n            double bal = withdraw(100.0, 150.0);\n        } catch (InsufficientFundsException e) {\n            System.out.println(\"Error: \" + e.getMessage());\n            System.out.printf(\"Need £%.2f more%n\", e.getShortage());\n        } catch (IllegalArgumentException e) {\n            System.out.println(\"Invalid: \" + e.getMessage());\n        } finally {\n            System.out.println(\"Finally always runs\");\n        }\n\n        // try-with-resources (auto-closes resources)\n        try (var scanner = new Scanner(\"42 hello\")) {\n            int number = scanner.nextInt();\n            System.out.println(\"Number: \" + number);\n        } catch (InputMismatchException e) {\n            System.out.println(\"Not a number!\");\n        }\n    }\n}",
                            Output="Error: Short by £50.00\nNeed £50.00 more\nFinally always runs\nNumber: 42",
                            Explanation="Custom exceptions extend Exception for checked or RuntimeException for unchecked. try-with-resources automatically closes AutoCloseable objects (files, streams, scanners) even if an exception occurs — no finally needed." }
                    }
                },
                new()
                {
                    Id = "generics", Title = "Generics & Type Safety",
                    CategoryId = "java", Difficulty = "Advanced",
                    ReadMinutes = 14, Rating = 4.8, Views = 175000,
                    PrevTopicId = "exceptions",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Generics enable type-safe code without runtime casting. Before generics, List stored Objects — you'd get ClassCastException at runtime. With generics, type errors are caught at compile time." },
                        new() { Type="heading", Content="Generic Wildcards" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Wildcard","Syntax","Meaning","Use When"} },
                            TableRows = new()
                            {
                                new(){"Unbounded","List<?>","Any type","Read-only, type doesn't matter"},
                                new(){"Upper bounded","List<? extends Number>","Number or subtype","Reading: accept Number and Integer"},
                                new(){"Lower bounded","List<? super Integer>","Integer or supertype","Writing: add Integers to list"},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="PECS Rule — Producer Extends, Consumer Super. Use 'extends' when you GET values out (list is a producer). Use 'super' when you PUT values in (list is a consumer)." },
                    },
                    Examples = new()
                    {
                        new() { Title="Generic Class & Bounded Wildcards", Language="java",
                            Code="// Generic Pair class\npublic class Pair<A, B> {\n    private final A first;\n    private final B second;\n\n    public Pair(A first, B second) {\n        this.first = first;\n        this.second = second;\n    }\n    public A getFirst()  { return first; }\n    public B getSecond() { return second; }\n\n    @Override\n    public String toString() {\n        return \"(\" + first + \", \" + second + \")\";\n    }\n}\n\n// Generic method with bound\npublic static <T extends Comparable<T>> T max(List<T> list) {\n    return list.stream().max(Comparator.naturalOrder())\n               .orElseThrow();\n}\n\n// Wildcard: sum any list of Numbers\npublic static double sum(List<? extends Number> list) {\n    return list.stream().mapToDouble(Number::doubleValue).sum();\n}\n\n// Usage\nPair<String, Integer> p = new Pair<>(\"Alice\", 95);\nSystem.out.println(p);                     // (Alice, 95)\n\nList<Integer> ints = List.of(3, 1, 4, 1, 5, 9);\nSystem.out.println(max(ints));             // 9\nSystem.out.println(sum(ints));             // 23.0\n\nList<Double> doubles = List.of(1.5, 2.5);\nSystem.out.println(sum(doubles));          // 4.0",
                            Output="(Alice, 95)\n9\n23.0\n4.0",
                            Explanation="Pair<A,B> is a generic class with two type parameters. max() uses <T extends Comparable<T>> so we can call compareTo(). sum() uses wildcard <? extends Number> to accept List<Integer>, List<Double>, List<Float> all from one method." }
                    }
                },
            }
        },

        // ══════════════ C# ════════════════════════════════════════════════════
        new TutorialCategory
        {
            Id = "csharp", Name = "C# / .NET", Icon = "fa fa-hashtag", IconColor = "#a78bfa",
            Description = "CLR, LINQ, async/await, records, pattern matching, Entity Framework",
            Difficulty = "Intermediate", TopicCount = 7, HourEstimate = 65,
            GradientClass = "grad-csharp",
            Topics = new List<TutorialTopic>
            {
                new()
                {
                    Id = "introduction", Title = "Introduction to C#",
                    CategoryId = "csharp", Difficulty = "Basic",
                    ReadMinutes = 10, Rating = 4.9, Views = 195000,
                    NextTopicId = "oop",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="C# (pronounced 'C Sharp') is a modern, statically-typed, object-oriented language developed by Microsoft. It runs on the .NET runtime (CLR) and is the primary language for Blazor, ASP.NET Core, Unity, and Windows apps." },
                        new() { Type="image", NoteType="violet-visual", Content="fa fa-hashtag",
                            TableHeaders = new() { new[]{"C# runs on .NET CLR: C# source → Roslyn compiler → IL bytecode → JIT → Native machine code"} } },
                        new() { Type="heading", Content="C# vs Java — Key Differences" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Feature","C#",".NET/Java Equiv"} },
                            TableRows = new()
                            {
                                new(){"Properties","Built-in get; set;","Manual getters/setters"},
                                new(){"LINQ","Native query syntax","Stream API"},
                                new(){"async/await","First-class, clean","CompletableFuture (verbose)"},
                                new(){"Records","record Point(int X, int Y)","Lombok @Value"},
                                new(){"Nullable","string? (explicit opt-in)","Optional<T>"},
                                new(){"Blazor","C# in browser via WASM","No direct equivalent"},
                                new(){"Delegates","Func<T>, Action<T>","Functional interfaces"},
                            }
                        },
                        new() { Type="heading", Content="Modern C# Features (C# 9–12)" },
                        new() { Type="paragraph", Content="• Top-level statements — no class wrapper needed for simple programs\n• Records — immutable data types in one line\n• Pattern matching — switch expressions with is patterns\n• Nullable reference types — compiler warns about null dereferences\n• Required members — enforce initialization\n• Primary constructors — parameters directly on class declaration" },
                        new() { Type="note", NoteType="success", Content="C# has a rapid release cycle (yearly with .NET). C# 12 / .NET 8 (2023) introduced primary constructors, collection expressions, and inline arrays. Always target the latest LTS version for production." },
                    },
                    Examples = new()
                    {
                        new() { Title="Modern C# Features Demo", Language="csharp",
                            Code="// Top-level statements (C# 9+) — no class needed\nusing System;\nusing System.Collections.Generic;\n\n// Record — immutable, value-equality, ToString() all auto-generated\nrecord Student(string Name, int Score, string Dept);\n\n// Pattern matching\nstring GetGrade(int score) => score switch\n{\n    >= 90 => \"A\",\n    >= 80 => \"B\",\n    >= 70 => \"C\",\n    _     => \"F\"\n};\n\n// Nullable reference types\nstring? maybeNull = null;\nstring definite   = maybeNull ?? \"default\"; // null-coalescing\n\nvar students = new List<Student>\n{\n    new(\"Alice\", 92, \"CS\"),\n    new(\"Bob\",   75, \"IT\"),\n    new(\"Carol\", 88, \"CS\"),\n};\n\n// LINQ + records\nforeach (var s in students)\n    Console.WriteLine($\"{s.Name}: {GetGrade(s.Score)}\");\n\n// Object deconstruction\nvar (name, score, dept) = students[0];\nConsole.WriteLine($\"Top student: {name} from {dept}\");",
                            Output="Alice: A\nBob: C\nCarol: B\nTop student: Alice from CS",
                            Explanation="Records auto-generate constructor, Equals, GetHashCode, and ToString. Switch expressions are cleaner than switch statements. The _ discard pattern is the default case. String interpolation $\"{}\" is cleaner than concatenation." }
                    }
                },
                new()
                {
                    Id = "oop", Title = "C# OOP — Classes, Interfaces & Records",
                    CategoryId = "csharp", Difficulty = "Intermediate",
                    ReadMinutes = 14, Rating = 4.9, Views = 210000,
                    PrevTopicId = "introduction", NextTopicId = "linq",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="C# OOP builds on the same 4 pillars as Java but with richer syntax: auto-properties, expression-bodied members, sealed, abstract, partial classes, and interface default implementations." },
                        new() { Type="heading", Content="Properties vs Fields" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Syntax","Type","Use When"} },
                            TableRows = new()
                            {
                                new(){"public int X { get; set; }","Auto-property","Simple read/write property"},
                                new(){"public int X { get; init; }","Init-only","Set once in constructor/initializer"},
                                new(){"public int X { get; private set; }","Asymmetric","Public read, private write"},
                                new(){"public int Area => Width * Height;","Computed","Calculated from other properties"},
                                new(){"required public string Name { get; init; }","Required","Must be set during construction"},
                            }
                        },
                        new() { Type="heading", Content="Interfaces in C#" },
                        new() { Type="paragraph", Content="Interfaces define contracts (method signatures, properties) without implementation. A class can implement multiple interfaces (unlike single-class inheritance). Since C# 8, interfaces can have default implementations." },
                        new() { Type="note", NoteType="success", Content="Prefer interfaces over abstract classes when defining contracts. Use abstract classes when you need shared state or partial implementation. Design to interfaces: 'IRepository repo' not 'SqlRepository repo'." },
                    },
                    Examples = new()
                    {
                        new() { Title="Interface + Abstract Class Pattern", Language="csharp",
                            Code="// Interface — defines the contract\npublic interface IShape\n{\n    double Area { get; }\n    double Perimeter { get; }\n    string Describe() => $\"{GetType().Name}: area={Area:F2}\"; // default impl (C# 8+)\n}\n\n// Abstract class — shared base\npublic abstract class Shape : IShape\n{\n    public string Color { get; init; } = \"black\";\n    public abstract double Area { get; }       // must override\n    public abstract double Perimeter { get; }\n}\n\n// Concrete implementations\npublic class Circle(double Radius) : Shape\n{\n    public override double Area      => Math.PI * Radius * Radius;\n    public override double Perimeter => 2 * Math.PI * Radius;\n}\n\npublic class Rectangle(double Width, double Height) : Shape\n{\n    public override double Area      => Width * Height;\n    public override double Perimeter => 2 * (Width + Height);\n}\n\n// Polymorphic usage\nList<IShape> shapes = [new Circle(5), new Rectangle(4, 6)];\nforeach (var s in shapes)\n    Console.WriteLine(s.Describe());",
                            Output="Circle: area=78.54\nRectangle: area=24.00",
                            Explanation="Primary constructors (C# 12): class Circle(double Radius) auto-creates a Radius property. Collection expressions [..] are new in C# 12. Interface default methods avoid breaking changes when adding to interfaces." }
                    }
                },
                new()
                {
                    Id = "linq", Title = "LINQ — Language Integrated Query",
                    CategoryId = "csharp", Difficulty = "Intermediate",
                    ReadMinutes = 16, Rating = 4.9, Views = 230000,
                    PrevTopicId = "oop", NextTopicId = "async",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="LINQ (Language Integrated Query) is one of C#'s most powerful features. It brings SQL-like query capabilities directly into C# for any IEnumerable<T> — lists, arrays, databases, XML, JSON." },
                        new() { Type="heading", Content="Method Syntax vs Query Syntax" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Operation","Method Syntax","Query Syntax"} },
                            TableRows = new()
                            {
                                new(){"Filter","Where(x => x > 5)","where x > 5"},
                                new(){"Transform","Select(x => x * 2)","select x * 2"},
                                new(){"Sort","OrderBy(x => x.Name)","orderby x.Name"},
                                new(){"Group","GroupBy(x => x.Dept)","group x by x.Dept"},
                                new(){"Join","Join(other, a => a.Id, b => b.Id, ...)","join b in other on a.Id equals b.Id"},
                                new(){"Aggregate","Sum() / Average() / Count()","(no direct syntax)"},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="LINQ is LAZY — the query only executes when you iterate it (foreach) or force it (ToList(), ToArray(), Count()). This is called 'deferred execution'. Call ToList() to execute immediately and cache results." },
                    },
                    Examples = new()
                    {
                        new() { Title="LINQ Comprehensive Examples", Language="csharp",
                            Code="record Product(string Name, string Category, decimal Price, int Stock);\n\nvar products = new List<Product>\n{\n    new(\"Laptop\",  \"Electronics\", 999.99m,  50),\n    new(\"Phone\",   \"Electronics\", 699.99m, 100),\n    new(\"Desk\",    \"Furniture\",   299.99m,  20),\n    new(\"Chair\",   \"Furniture\",   199.99m,  35),\n    new(\"Monitor\", \"Electronics\", 399.99m,  60),\n};\n\n// 1. Filter + Sort + Transform\nvar affordable = products\n    .Where(p => p.Price < 500)\n    .OrderBy(p => p.Price)\n    .Select(p => $\"{p.Name}: £{p.Price:F2}\");\naffordable.ToList().ForEach(Console.WriteLine);\n\n// 2. Aggregation\nConsole.WriteLine($\"Avg price: £{products.Average(p => p.Price):F2}\");\nConsole.WriteLine($\"Total stock: {products.Sum(p => p.Stock)}\");\n\n// 3. Grouping\nvar byCategory = products\n    .GroupBy(p => p.Category)\n    .Select(g => new { Category = g.Key, Count = g.Count(), AvgPrice = g.Average(p => p.Price) });\nforeach (var g in byCategory)\n    Console.WriteLine($\"{g.Category}: {g.Count} items, avg £{g.AvgPrice:F2}\");\n\n// 4. First, Any, All\nvar cheapest = products.MinBy(p => p.Price);\nConsole.WriteLine($\"Cheapest: {cheapest?.Name}\");",
                            Output="Chair: £199.99\nDesk: £299.99\nMonitor: £399.99\nAvg price: £519.99\nTotal stock: 265\nElectronics: 3 items, avg £699.99\nFurniture: 2 items, avg £249.99\nCheapest: Chair",
                            Explanation="Anonymous types (new { ... }) are great for projection. MinBy/MaxBy (C# 6+) find the element with the min/max of a property. GroupBy returns IGrouping<TKey, TElement> — each group has a Key and is itself IEnumerable." }
                    }
                },
                new()
                {
                    Id = "async", Title = "Async / Await & Task Parallel Library",
                    CategoryId = "csharp", Difficulty = "Advanced",
                    ReadMinutes = 16, Rating = 4.8, Views = 198000,
                    PrevTopicId = "linq", NextTopicId = "generics",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="async/await makes asynchronous code readable as synchronous code — no callbacks, no state machines. Under the hood, the compiler transforms async methods into a state machine that doesn't block threads." },
                        new() { Type="image", NoteType="violet-visual", Content="fa fa-sync-alt",
                            TableHeaders = new() { new[]{"async/await: Thread is released during await, re-acquired on continuation. No blocking."} } },
                        new() { Type="heading", Content="async/await Rules" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Rule","Detail"} },
                            TableRows = new()
                            {
                                new(){"Return type","Task (void), Task<T> (value), ValueTask<T> (perf)"},
                                new(){"Don't use async void","Exceptions can't be caught; use async Task"},
                                new(){"ConfigureAwait(false)","In libraries: don't capture sync context"},
                                new(){"Task.WhenAll","Run multiple tasks in parallel"},
                                new(){"Task.WhenAny","Continue when first task completes"},
                                new(){"CancellationToken","Always accept CancellationToken in public async APIs"},
                            }
                        },
                        new() { Type="note", NoteType="warning", Content="Common pitfall: calling .Result or .Wait() on a Task causes deadlocks in ASP.NET and Blazor (blocks the thread waiting for itself). Always 'await' — never block. Exception: top-level synchronous code like Main() before .NET 5." },
                    },
                    Examples = new()
                    {
                        new() { Title="Async Patterns — Sequential, Parallel, Cancel", Language="csharp",
                            Code="using System;\nusing System.Net.Http;\nusing System.Threading;\nusing System.Threading.Tasks;\n\npublic class AsyncDemo\n{\n    private static readonly HttpClient _http = new();\n\n    // Basic async method\n    public static async Task<string> FetchAsync(string url, CancellationToken ct = default)\n    {\n        var response = await _http.GetStringAsync(url, ct);\n        return response[..50]; // first 50 chars\n    }\n\n    // Sequential — one after another\n    public static async Task SequentialAsync()\n    {\n        var a = await FetchAsync(\"https://httpbin.org/get\");\n        var b = await FetchAsync(\"https://httpbin.org/ip\");\n        Console.WriteLine($\"Sequential: {a.Length + b.Length} chars\");\n    }\n\n    // Parallel — run simultaneously\n    public static async Task ParallelAsync()\n    {\n        var tasks = new[]\n        {\n            FetchAsync(\"https://httpbin.org/get\"),\n            FetchAsync(\"https://httpbin.org/uuid\"),\n            FetchAsync(\"https://httpbin.org/ip\"),\n        };\n        var results = await Task.WhenAll(tasks);\n        Console.WriteLine($\"Parallel: {results.Length} responses\");\n    }\n\n    // With cancellation\n    public static async Task WithCancellationAsync()\n    {\n        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));\n        try\n        {\n            await Task.Delay(5000, cts.Token);\n        }\n        catch (OperationCanceledException)\n        {\n            Console.WriteLine(\"Operation cancelled after 2s timeout\");\n        }\n    }\n}",
                            Output="Sequential: completes one request then the next (slower)\nParallel: all 3 requests run simultaneously (3x faster)\nOperation cancelled after 2s timeout",
                            Explanation="Task.WhenAll() is the key to parallel async — start all tasks, then await all. This is 3x faster than sequential awaits. CancellationTokenSource with a timeout prevents runaway operations." }
                    }
                },
                RichContentLibrary.CSharpGenerics(),
            }
        },

        // ══════════════ BLAZOR ════════════════════════════════════════════════
        new TutorialCategory
        {
            Id = "blazor", Name = "Blazor", Icon = "fa fa-fire", IconColor = "#6366f1",
            Description = "WebAssembly, Server, Components, Routing, SignalR, JS Interop",
            Difficulty = "Intermediate", TopicCount = 6, HourEstimate = 60,
            GradientClass = "grad-blazor",
            Topics = new List<TutorialTopic>
            {
                new()
                {
                    Id = "introduction", Title = "What is Blazor?",
                    CategoryId = "blazor", Difficulty = "Basic",
                    ReadMinutes = 12, Rating = 4.8, Views = 145000,
                    NextTopicId = "components",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Blazor is Microsoft's web framework for building interactive UIs using C# instead of JavaScript. It runs on .NET and enables a full C# stack — from database to browser." },
                        new() { Type="image", NoteType="violet-visual", Content="fa fa-fire",
                            TableHeaders = new() { new[]{"Blazor: C# → Razor Components → HTML/DOM. No JavaScript required for UI logic."} } },
                        new() { Type="heading", Content="Blazor Hosting Models Compared" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Model","Runtime","Connection","Pros","Cons"} },
                            TableRows = new()
                            {
                                new(){"Blazor Server","Server (.NET)","SignalR WebSocket","Fast load, full .NET access","Latency per interaction, needs connection"},
                                new(){"Blazor WASM","Browser (WASM)","HTTP only (offline capable)","True SPA, no server needed","Large initial download, limited .NET API"},
                                new(){"Blazor Hybrid","Device (.NET MAUI)","N/A (native)","Desktop/mobile, full OS access","Native app deployment"},
                                new(){"Auto (.NET 8)","Server → WASM","Both","Best of server + WASM","More complex setup"},
                            }
                        },
                        new() { Type="diagram",
                            TableRows = new()
                            {
                                new(){"Browser (User)"},
                                new(){"→"},
                                new(){"*Razor Component (.razor file)"},
                                new(){"→"},
                                new(){"HTML Rendering","→","C# Logic (@code block)"},
                                new(){"→"},
                                new(){"DOM Update (Blazor diffing)"},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="For .NET 8+ projects, use the new 'Auto' render mode — it starts as Blazor Server (fast first load), then downloads WASM in the background and switches to client-side rendering automatically." },
                    },
                    Examples = new()
                    {
                        new() { Title="Counter.razor — Your First Blazor Component", Language="razor",
                            Code="@page \"/counter\"\n\n<PageTitle>Counter – Epistemic</PageTitle>\n\n<div class=\"counter-card\">\n    <h2>Interactive Counter</h2>\n    <p>Current count: <strong>@count</strong></p>\n\n    <!-- Progress bar driven by C# state -->\n    <div class=\"progress-bar\" style=\"width: @(Math.Min(count * 10, 100))%\"></div>\n\n    <div class=\"d-flex gap-2 mt-3\">\n        <button class=\"btn ep-btn-primary\" @onclick=\"Increment\">+1</button>\n        <button class=\"btn ep-btn-outline\" @onclick=\"Decrement\" disabled=\"@(count <= 0)\">-1</button>\n        <button class=\"btn ep-btn-outline\" @onclick=\"Reset\">Reset</button>\n    </div>\n\n    @if (count >= 10)\n    {\n        <div class=\"alert alert-success mt-3\">\n            🎉 You reached 10! Great job!\n        </div>\n    }\n</div>\n\n@code {\n    private int count = 0;\n\n    // Event handlers — called by @onclick\n    private void Increment() => count++;\n    private void Decrement() => count = Math.Max(0, count - 1);\n    private void Reset()     => count = 0;\n\n    // Blazor re-renders automatically when state changes\n}",
                            Output="Clicking +1 increments count and Blazor re-renders the progress bar and conditional message. No JavaScript, no manual DOM manipulation.",
                            Explanation="@onclick wires DOM events to C# methods. Blazor tracks state changes and re-renders the component automatically — only the changed parts update (virtual DOM diffing). @(expression) embeds C# expressions in HTML." }
                    }
                },
                new()
                {
                    Id = "components", Title = "Components — Parameters, Events & Cascading",
                    CategoryId = "blazor", Difficulty = "Intermediate",
                    ReadMinutes = 15, Rating = 4.9, Views = 128000,
                    PrevTopicId = "introduction", NextTopicId = "lifecycle",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Components are the building blocks of Blazor apps. Each .razor file is a self-contained component with markup + code. Components can be nested, accept parameters from parents, and emit events to parents." },
                        new() { Type="heading", Content="Data Flow in Blazor" },
                        new() { Type="diagram",
                            TableRows = new()
                            {
                                new(){"Parent Component"},
                                new(){"→"},
                                new(){"Parameters flow DOWN →","*Child Component","← Events bubble UP (EventCallback)"},
                                new(){"→"},
                                new(){"CascadingValue flows to all descendants"},
                            }
                        },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Mechanism","Direction","Use When"} },
                            TableRows = new()
                            {
                                new(){"[Parameter]","Parent → Child","Pass data to child"},
                                new(){"EventCallback<T>","Child → Parent","Notify parent of change"},
                                new(){"CascadingValue","Ancestor → All descendants","Theme, auth state, locale"},
                                new(){"[Inject] service","DI Container → Component","Access shared services"},
                                new(){"StateContainer service","Any → Any","Global shared state"},
                            }
                        },
                        new() { Type="note", NoteType="warning", Content="Never mutate a [Parameter] value inside the child component — it breaks the one-way data flow and causes confusing bugs. Instead, emit an EventCallback to tell the parent to update its state, which flows back down as a new parameter value." },
                    },
                    Examples = new()
                    {
                        new() { Title="Parent–Child Component Communication", Language="razor",
                            Code="@* ──── Child: RatingWidget.razor ──── *@\n<div class=\"rating-widget\">\n    <p>Rate this tutorial:</p>\n    @for (int i = 1; i <= 5; i++)\n    {\n        var star = i;\n        <span class=\"star @(star <= CurrentRating ? \"filled\" : \"\")\"\n              @onclick=\"() => SelectRating(star)\">★</span>\n    }\n    @if (CurrentRating > 0)\n    {\n        <span class=\"rating-text\">@CurrentRating / 5 stars</span>\n    }\n</div>\n\n@code {\n    [Parameter] public int CurrentRating { get; set; }\n    [Parameter] public EventCallback<int> OnRatingChanged { get; set; }\n\n    private async Task SelectRating(int rating)\n    {\n        await OnRatingChanged.InvokeAsync(rating); // Notify parent\n    }\n}\n\n@* ──── Parent: TutorialPage.razor ──── *@\n<h2>@tutorialTitle</h2>\n<p>Your rating: @userRating stars</p>\n\n<RatingWidget CurrentRating=\"@userRating\"\n               OnRatingChanged=\"HandleRatingChanged\" />\n\n@if (userRating >= 4)\n{\n    <div class=\"success-msg\">Thanks for the positive feedback! 🎉</div>\n}\n\n@code {\n    private string tutorialTitle = \"Introduction to Blazor\";\n    private int userRating = 0;\n\n    private void HandleRatingChanged(int newRating)\n    {\n        userRating = newRating; // Update parent state\n        // Parameter flows back down to child automatically\n    }\n}",
                            Output="Clicking a star calls SelectRating → fires OnRatingChanged → parent updates userRating → re-renders both parent and child with new rating.",
                            Explanation="EventCallback<int> is Blazor's typed event system. The child doesn't own the state — it notifies the parent. The parent owns state and passes it back as CurrentRating. This one-way flow prevents bugs." }
                    }
                },
                new()
                {
                    Id = "lifecycle", Title = "Component Lifecycle",
                    CategoryId = "blazor", Difficulty = "Intermediate",
                    ReadMinutes = 12, Rating = 4.8, Views = 110000,
                    PrevTopicId = "components", NextTopicId = "routing",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Every Blazor component goes through a lifecycle: initialize → render → parameters change → re-render → dispose. Understanding these hooks is essential for efficient data loading and resource cleanup." },
                        new() { Type="diagram",
                            TableRows = new()
                            {
                                new(){"Component Created"},
                                new(){"→"},
                                new(){"SetParametersAsync"},
                                new(){"→"},
                                new(){"*OnInitialized(Async) — runs ONCE"},
                                new(){"→"},
                                new(){"OnParametersSet(Async)"},
                                new(){"→"},
                                new(){"ShouldRender?","→","OnAfterRender(Async)"},
                                new(){"→"},
                                new(){"[Parameters change → back to OnParametersSet]"},
                                new(){"→"},
                                new(){"Dispose() — cleanup"},
                            }
                        },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Method","When","Common Use"} },
                            TableRows = new()
                            {
                                new(){"OnInitialized(Async)","Once on first render","Fetch initial data from API"},
                                new(){"OnParametersSet(Async)","Every parameter change","React to parent passing new props"},
                                new(){"ShouldRender()","Before every re-render","Return false to skip render (perf)"},
                                new(){"OnAfterRender(Async)","After DOM is updated","JS interop, focus elements"},
                                new(){"Dispose()","Component removed from DOM","Cancel subscriptions, free resources"},
                            }
                        },
                        new() { Type="note", NoteType="warning", Content="OnAfterRender runs AFTER the DOM is painted. It's the only safe place to call JavaScript interop (IJSRuntime) because the DOM elements exist at that point. Calling JS interop in OnInitialized will fail — the elements don't exist yet." },
                    },
                    Examples = new()
                    {
                        new() { Title="Full Lifecycle Demo with Data Loading", Language="razor",
                            Code="@page \"/lifecycle-demo\"\n@inject HttpClient Http\n@implements IDisposable\n\n<h2>Lifecycle Demo</h2>\n\n@if (isLoading)\n{\n    <div class=\"ep-spinner\">Loading data...</div>\n}\nelse if (errorMessage != null)\n{\n    <div class=\"art-note warning\">@errorMessage</div>\n}\nelse\n{\n    <ul>\n        @foreach (var item in items)\n        {\n            <li>@item</li>\n        }\n    </ul>\n}\n\n<p>Re-renders: @renderCount</p>\n\n@code {\n    [Parameter] public string? CategoryId { get; set; }\n\n    private List<string> items = new();\n    private bool isLoading = true;\n    private string? errorMessage;\n    private int renderCount = 0;\n    private CancellationTokenSource cts = new();\n\n    // Runs ONCE — ideal for initial API call\n    protected override async Task OnInitializedAsync()\n    {\n        await LoadDataAsync();\n    }\n\n    // Runs when CategoryId parameter changes\n    protected override async Task OnParametersSetAsync()\n    {\n        if (!isLoading) // skip on first render (OnInitialized handles it)\n            await LoadDataAsync();\n    }\n\n    protected override bool ShouldRender()\n    {\n        renderCount++;\n        return true; // return false to skip this render\n    }\n\n    private async Task LoadDataAsync()\n    {\n        isLoading = true; errorMessage = null;\n        try\n        {\n            await Task.Delay(500, cts.Token); // simulate API\n            items = new List<string> { \"Blazor\", \"C#\", \".NET 8\" };\n        }\n        catch (OperationCanceledException) { /* component disposed */ }\n        catch (Exception ex) { errorMessage = ex.Message; }\n        finally { isLoading = false; }\n    }\n\n    // ALWAYS implement IDisposable to cancel pending tasks\n    public void Dispose() => cts.Cancel();\n}",
                            Output="Shows spinner while loading, then displays items. Re-renders count tracks how many times ShouldRender() was called. Dispose cancels any in-flight requests when navigating away.",
                            Explanation="Always cancel pending async operations in Dispose() — otherwise you'll get 'Cannot access a disposed object' errors. The CancellationTokenSource pattern shown here is the standard way to handle component disposal in Blazor." }
                    }
                },
                new()
                {
                    Id = "routing", Title = "Routing & Navigation",
                    CategoryId = "blazor", Difficulty = "Intermediate",
                    ReadMinutes = 10, Rating = 4.7, Views = 98000,
                    PrevTopicId = "lifecycle", NextTopicId = "forms",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Blazor uses client-side routing via the <Router> component. Routes are defined with @page directives. Parameters are encoded in the URL and bound to [Parameter] properties." },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Route Pattern","Example URL","Captures"} },
                            TableRows = new()
                            {
                                new(){"@page \"/\"","https://app.com/","Home page"},
                                new(){"@page \"/tutorial/{Id}\"","/tutorial/java","Id = \"java\""},
                                new(){"@page \"/tutorial/{Id}/{Topic?}\"","/tutorial/java/oop","Id=\"java\", Topic=\"oop\""},
                                new(){"@page \"/item/{Id:int}\"","/item/42","Id = 42 (parsed as int)"},
                                new(){"@page \"/items/{*rest}\"","/items/a/b/c","rest = \"a/b/c\""},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="Use NavigationManager.NavigateTo(\"/path\") for programmatic navigation. Use NavigationManager.Uri to get the current URL. Subscribe to NavigationManager.LocationChanged to react to navigation events." },
                    },
                    Examples = new()
                    {
                        new() { Title="Routing with Parameters & Programmatic Navigation", Language="razor",
                            Code="@page \"/tutorial/{CategoryId}\"\n@page \"/tutorial/{CategoryId}/{TopicId}\"\n@inject NavigationManager Nav\n@inject TutorialService TutSvc\n\n<nav class=\"breadcrumb\">\n    <a href=\"/\">Home</a> &rsaquo;\n    <a href=\"/tutorials\">Tutorials</a> &rsaquo;\n    <a href=\"/tutorial/@CategoryId\">@CategoryId</a>\n    @if (TopicId != null) { <text> &rsaquo; @TopicId</text> }\n</nav>\n\n@if (tutorial != null)\n{\n    <h1>@tutorial.Title</h1>\n    <button @onclick=\"GoToNext\">Next Topic</button>\n    <button @onclick=\"() => Nav.NavigateTo(\\\"/tutorials\\\")\">All Tutorials</button>\n}\n\n@code {\n    [Parameter] public string CategoryId { get; set; } = \"\";\n    [Parameter] public string? TopicId   { get; set; }\n\n    private TutorialTopic? tutorial;\n\n    protected override void OnParametersSet()\n    {\n        // Called every time URL params change (without page reload!)\n        tutorial = TopicId != null\n            ? TutSvc.GetTopic(CategoryId, TopicId)\n            : null;\n    }\n\n    private void GoToNext()\n    {\n        if (tutorial?.NextTopicId is string next)\n            Nav.NavigateTo($\"/tutorial/{CategoryId}/{next}\");\n        else\n            Nav.NavigateTo($\"/quiz/{CategoryId}\"); // end of tutorial\n    }\n}",
                            Output="Multiple @page directives make the same component handle both /tutorial/java and /tutorial/java/oop. OnParametersSet re-runs on every navigation change without reloading the page.",
                            Explanation="Multiple @page directives on one component = one component handles multiple URL patterns. The optional parameter TopicId (with ?) is null when only the category URL is used. Nav.NavigateTo() is Blazor's SPA navigation — no page reload." }
                    }
                },
                RichContentLibrary.BlazorForms(),
            }
        },

        // ══════════════ ASP.NET ═══════════════════════════════════════════════
        new TutorialCategory
        {
            Id = "aspnet", Name = "ASP.NET Core", Icon = "fa fa-server", IconColor = "#10b981",
            Description = "MVC, Web API, Minimal APIs, Middleware, Entity Framework Core",
            Difficulty = "Advanced", TopicCount = 5, HourEstimate = 75,
            GradientClass = "grad-aspnet",
            Topics = new List<TutorialTopic>
            {
                new()
                {
                    Id = "introduction", Title = "ASP.NET Core Overview",
                    CategoryId = "aspnet", Difficulty = "Intermediate",
                    ReadMinutes = 12, Rating = 4.8, Views = 175000,
                    NextTopicId = "middleware",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="ASP.NET Core is a cross-platform, high-performance web framework built on .NET. It supports multiple patterns: MVC, Web API, Razor Pages, Minimal APIs, gRPC, and Blazor — all from the same framework." },
                        new() { Type="image", NoteType="violet-visual", Content="fa fa-server",
                            TableHeaders = new() { new[]{"ASP.NET Core: Browser → Kestrel → Middleware Pipeline → MVC/API/Blazor → Response"} } },
                        new() { Type="heading", Content="Choosing the Right ASP.NET Pattern" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Pattern","Best For","Key Attribute"} },
                            TableRows = new()
                            {
                                new(){"MVC","Traditional web apps with server-rendered HTML","[Controller], View()"},
                                new(){"Web API","REST APIs returning JSON/XML","[ApiController], Ok(data)"},
                                new(){"Minimal API","Lightweight microservices","app.MapGet(\"/\", ...)"},
                                new(){"Razor Pages","Page-focused server HTML (MVVM-like)","[BindProperty], PageModel"},
                                new(){"Blazor Server","Interactive C# UI with SignalR","@page, @code {}"},
                                new(){"gRPC","High-performance binary RPC",".proto files, channel"},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="For new projects: use Minimal APIs for microservices (less boilerplate), Web API for traditional REST, Blazor for interactive UI. All patterns can coexist in the same ASP.NET Core app via Program.cs routing." },
                    },
                    Examples = new()
                    {
                        new() { Title="Program.cs — Minimal API + Web API side by side", Language="csharp",
                            Code="var builder = WebApplication.CreateBuilder(args);\n\n// Register services\nbuilder.Services.AddControllers();\nbuilder.Services.AddEndpointsApiExplorer();\nbuilder.Services.AddSwaggerGen();\nbuilder.Services.AddScoped<ITutorialRepository, TutorialRepository>();\nbuilder.Services.AddDbContext<AppDbContext>(opts =>\n    opts.UseSqlite(\"Data Source=epistemic.db\"));\n\nvar app = builder.Build();\n\n// Middleware pipeline\nif (app.Environment.IsDevelopment())\n{\n    app.UseSwagger();\n    app.UseSwaggerUI();\n}\napp.UseHttpsRedirection();\napp.UseAuthentication();\napp.UseAuthorization();\napp.MapControllers(); // MVC / Web API controllers\n\n// Minimal API endpoints (co-exist with controllers)\napp.MapGet(\"/api/health\", () => new { Status = \"OK\", Time = DateTime.UtcNow });\n\napp.MapGet(\"/api/categories\", async (ITutorialRepository repo) =>\n    Results.Ok(await repo.GetAllCategoriesAsync()));\n\napp.MapGet(\"/api/categories/{id}\", async (string id, ITutorialRepository repo) =>\n{\n    var cat = await repo.GetCategoryAsync(id);\n    return cat is null ? Results.NotFound() : Results.Ok(cat);\n});\n\napp.MapPost(\"/api/categories\", async (TutorialCategory cat, ITutorialRepository repo) =>\n{\n    await repo.AddCategoryAsync(cat);\n    return Results.Created($\"/api/categories/{cat.Id}\", cat);\n});\n\napp.Run();",
                            Output="GET /api/health → 200 {\"status\":\"OK\",\"time\":\"...\"}\nGET /api/categories → 200 [{id:\"java\",...},{id:\"python\",...}]\nGET /api/categories/java → 200 {id:\"java\",name:\"Java\",...}\nGET /api/categories/unknown → 404 Not Found\nPOST /api/categories → 201 Created",
                            Explanation="builder.Services registers DI services. app.Use* configures middleware. Minimal API endpoints are lambda functions — great for simple CRUD. Results.Ok/NotFound/Created return proper HTTP status codes automatically." }
                    }
                },
                new()
                {
                    Id = "middleware", Title = "Middleware Pipeline",
                    CategoryId = "aspnet", Difficulty = "Advanced",
                    ReadMinutes = 14, Rating = 4.7, Views = 142000,
                    PrevTopicId = "introduction", NextTopicId = "di",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Middleware are components in the ASP.NET Core request pipeline. Each middleware can: process the request, pass it to the next middleware (call next()), modify the response, or short-circuit (not call next)." },
                        new() { Type="diagram",
                            TableRows = new()
                            {
                                new(){"HTTP Request"},
                                new(){"→"},
                                new(){"HTTPS Redirection","→","Static Files","→","Authentication"},
                                new(){"→"},
                                new(){"Authorization","→","*Routing","→","Endpoint (Controller)"},
                                new(){"→"},
                                new(){"Response flows back through all middleware"},
                            }
                        },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Middleware","Method","Purpose"} },
                            TableRows = new()
                            {
                                new(){"HTTPS Redirect","UseHttpsRedirection()","Redirect HTTP → HTTPS"},
                                new(){"Static Files","UseStaticFiles()","Serve wwwroot files"},
                                new(){"Routing","UseRouting()","Match URL to endpoint"},
                                new(){"Authentication","UseAuthentication()","Identify who the user is"},
                                new(){"Authorization","UseAuthorization()","Check what user can do"},
                                new(){"Exception Handler","UseExceptionHandler()","Global error handling"},
                                new(){"CORS","UseCors()","Cross-origin request policy"},
                                new(){"Custom","app.Use(async (ctx, next) => {})","Inline middleware lambda"},
                            }
                        },
                        new() { Type="note", NoteType="warning", Content="Order matters! UseAuthentication() must come BEFORE UseAuthorization(). UseRouting() must come BEFORE UseEndpoints(). Placing middleware in the wrong order causes subtle bugs that are hard to diagnose." },
                    },
                    Examples = new()
                    {
                        new() { Title="Custom Middleware — Request Logger + Timer", Language="csharp",
                            Code="using System.Diagnostics;\n\n// Option 1: Inline middleware\napp.Use(async (context, next) =>\n{\n    var sw = Stopwatch.StartNew();\n    Console.WriteLine($\"→ {context.Request.Method} {context.Request.Path}\");\n\n    await next(context); // call next middleware\n\n    sw.Stop();\n    Console.WriteLine($\"← {context.Response.StatusCode} in {sw.ElapsedMilliseconds}ms\");\n});\n\n// Option 2: Class-based middleware (reusable, testable)\npublic class RequestLoggingMiddleware(RequestDelegate next,\n    ILogger<RequestLoggingMiddleware> logger)\n{\n    public async Task InvokeAsync(HttpContext ctx)\n    {\n        var sw = Stopwatch.StartNew();\n        logger.LogInformation(\"{Method} {Path} started\",\n            ctx.Request.Method, ctx.Request.Path);\n\n        await next(ctx);\n\n        logger.LogInformation(\"{Method} {Path} → {Status} in {Ms}ms\",\n            ctx.Request.Method, ctx.Request.Path,\n            ctx.Response.StatusCode, sw.ElapsedMilliseconds);\n    }\n}\n\n// Register in Program.cs:\napp.UseMiddleware<RequestLoggingMiddleware>();\n\n// Option 3: Extension method for cleaner registration\npublic static class MiddlewareExtensions\n{\n    public static IApplicationBuilder UseRequestLogging(\n        this IApplicationBuilder app) =>\n        app.UseMiddleware<RequestLoggingMiddleware>();\n}\n// Usage: app.UseRequestLogging();",
                            Output="→ GET /api/tutorials started\n← GET /api/tutorials → 200 in 24ms\n→ POST /api/categories started\n← POST /api/categories → 201 in 87ms",
                            Explanation="The middleware wraps next(ctx) — code BEFORE next runs on request, code AFTER runs on response. Class-based middleware uses constructor injection (primary constructor syntax). Extension methods give clean app.UseXxx() APIs." }
                    }
                },
                RichContentLibrary.AspNetDependencyInjection(),
            }
        },

        // ══════════════ PYTHON ════════════════════════════════════════════════
        new TutorialCategory
        {
            Id = "python", Name = "Python", Icon = "fab fa-python", IconColor = "#3b82f6",
            Description = "Syntax, OOP, decorators, async, Django, data science",
            Difficulty = "Beginner", TopicCount = 5, HourEstimate = 80,
            GradientClass = "grad-python",
            Topics = new List<TutorialTopic>
            {
                new()
                {
                    Id = "introduction", Title = "Introduction to Python",
                    CategoryId = "python", Difficulty = "Basic",
                    ReadMinutes = 9, Rating = 4.9, Views = 380000,
                    NextTopicId = "control",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Python is a high-level, interpreted, dynamically-typed language known for its clean, readable syntax. Created by Guido van Rossum in 1991, it is now the world's most popular programming language." },
                        new() { Type="image", NoteType="python-visual", Content="fab fa-python",
                            TableHeaders = new() { new[]{"Python: .py source → CPython interpreter → Bytecode (.pyc) → PVM execution"} } },
                        new() { Type="heading", Content="Python vs Java/C# — Key Differences" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Feature","Python","Java / C#"} },
                            TableRows = new()
                            {
                                new(){"Typing","Dynamic (types at runtime)","Static (types at compile time)"},
                                new(){"Syntax","Indentation-based, no {}","Curly braces {}"},
                                new(){"Variables","No type declaration","Must declare type"},
                                new(){"Compilation","Interpreted (JIT in CPython)","Compiled to bytecode/IL"},
                                new(){"Null","None","null"},
                                new(){"String format","f\"Hello {name}\"","$\"Hello {name}\" / String.format"},
                                new(){"Lists","list = [1, 2, 3]","ArrayList / List<T>"},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="Python uses indentation (4 spaces) to define code blocks — no curly braces. This forces readable code but means mixing tabs and spaces causes IndentationError. Always use spaces, never tabs." },
                    },
                    Examples = new()
                    {
                        new() { Title="Python Fundamentals", Language="python",
                            Code="# Variables — no type declaration needed\nname    = \"Epistemic\"\nversion = 3.12\nactive  = True\nscore   = None  # Python's null\n\n# f-strings (Python 3.6+) — cleaner than concatenation\nprint(f\"Welcome to {name} v{version}!\")\nprint(f\"Active: {active}, Score: {score}\")\n\n# Multiple assignment\nx, y, z = 1, 2, 3\nfirst, *rest = [10, 20, 30, 40]  # splat operator\nprint(f\"first={first}, rest={rest}\")\n\n# Type conversion\nnum_str = \"42\"\nnum     = int(num_str)      # str → int\nfloat_  = float(\"3.14\")    # str → float\nback    = str(num)          # int → str\nprint(f\"Types: {type(num).__name__}, {type(float_).__name__}\")\n\n# List comprehension — Pythonic way\nsquares = [x**2 for x in range(1, 6)]\nevens   = [x for x in range(20) if x % 2 == 0]\nprint(f\"Squares: {squares}\")\nprint(f\"Evens:   {evens[:5]}\")  # slice: first 5",
                            Output="Welcome to Epistemic v3.12!\nActive: True, Score: None\nfirst=10, rest=[20, 30, 40]\nTypes: int, float\nSquares: [1, 4, 9, 16, 25]\nEvens:   [0, 2, 4, 6, 8]",
                            Explanation="*rest (splat) captures remaining items into a list. List comprehension [expr for x in iterable if condition] creates lists in one line — more Pythonic than for-loop append. Slicing [start:stop:step] extracts sub-lists." }
                    }
                },
                new()
                {
                    Id = "control", Title = "Control Flow & Functions",
                    CategoryId = "python", Difficulty = "Basic",
                    ReadMinutes = 10, Rating = 4.8, Views = 295000,
                    PrevTopicId = "introduction", NextTopicId = "oop",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Python functions are first-class objects — they can be assigned to variables, passed as arguments, and returned from other functions. This enables functional programming patterns like decorators and closures." },
                        new() { Type="heading", Content="Function Features" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Feature","Syntax","Example"} },
                            TableRows = new()
                            {
                                new(){"Default args","def f(x, y=10):","f(5) → x=5, y=10"},
                                new(){"*args (variadic)","def f(*args):","f(1,2,3) → args=(1,2,3)"},
                                new(){"**kwargs (keyword)","def f(**kwargs):","f(a=1) → kwargs={'a':1}"},
                                new(){"Type hints","def f(x: int) -> str:","Docs + IDE support"},
                                new(){"Lambda","lambda x: x*2","sorted(lst, key=lambda x: x.age)"},
                                new(){"Walrus :=","while (n:=int(input()))>0:","Assign and test in one"},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="Always add type hints to function signatures — they don't affect runtime behaviour but dramatically improve IDE autocomplete, catch bugs early, and make code self-documenting." },
                    },
                    Examples = new()
                    {
                        new() { Title="Functions, Closures & Higher-Order Functions", Language="python",
                            Code="from typing import Callable\n\n# Type-annotated function\ndef calculate_grade(score: float, *, pass_mark: float = 50.0) -> str:\n    \"\"\"Determine grade from score.\"\"\"\n    return (\n        \"A\" if score >= 90 else\n        \"B\" if score >= 80 else\n        \"C\" if score >= 70 else\n        \"F\" if score < pass_mark else \"D\"\n    )\n\n# *args and **kwargs\ndef log(*messages: str, level: str = \"INFO\") -> None:\n    for msg in messages:\n        print(f\"[{level}] {msg}\")\n\nlog(\"Server started\", \"DB connected\", level=\"INFO\")\nlog(\"Disk full\", level=\"ERROR\")\n\n# Higher-order function (takes/returns function)\ndef make_multiplier(factor: int) -> Callable[[int], int]:\n    # Closure — 'factor' is captured\n    def multiplier(x: int) -> int:\n        return x * factor\n    return multiplier\n\ndouble = make_multiplier(2)\ntriple = make_multiplier(3)\nprint(double(5), triple(5))  # 10 15\n\n# Lambda with sorted\nstudents = [(\"Alice\", 92), (\"Bob\", 75), (\"Carol\", 88)]\nranked = sorted(students, key=lambda s: s[1], reverse=True)\nprint([(name, score) for name, score in ranked])",
                            Output="[INFO] Server started\n[INFO] DB connected\n[ERROR] Disk full\n10 15\n[('Alice', 92), ('Carol', 88), ('Bob', 75)]",
                            Explanation="Keyword-only args (after *) must be passed by name: calculate_grade(85, pass_mark=60). Closures capture enclosing scope variables — factor is remembered even after make_multiplier returns. Lambda is ideal for short key functions." }
                    }
                },
                new()
                {
                    Id = "oop", Title = "Python OOP — Classes & Dataclasses",
                    CategoryId = "python", Difficulty = "Intermediate",
                    ReadMinutes = 14, Rating = 4.8, Views = 245000,
                    PrevTopicId = "control", NextTopicId = "decorators",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Python supports full OOP with classes, inheritance, polymorphism, and special (dunder) methods. Dataclasses (@dataclass) auto-generate boilerplate like __init__, __repr__, and __eq__." },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Dunder Method","When Called","Java Equivalent"} },
                            TableRows = new()
                            {
                                new(){"__init__","Object creation","Constructor"},
                                new(){"__str__","str(obj) / print(obj)","toString()"},
                                new(){"__repr__","repr(obj) / debug","toString() (developer-facing)"},
                                new(){"__eq__","obj1 == obj2","equals()"},
                                new(){"__lt__","obj1 < obj2","compareTo() < 0"},
                                new(){"__len__","len(obj)","size() / length()"},
                                new(){"__getitem__","obj[key]","get() / []operator"},
                                new(){"__enter__/__exit__","with obj: block","AutoCloseable / try-with-resources"},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="Use @dataclass for data-holding classes (records/POJOs). Use @property for computed attributes. Use @classmethod for alternative constructors. Use @staticmethod for utility functions that don't need self or cls." },
                    },
                    Examples = new()
                    {
                        new() { Title="@dataclass + OOP Best Practices", Language="python",
                            Code="from dataclasses import dataclass, field\nfrom typing import ClassVar\nfrom datetime import datetime\n\n@dataclass\nclass Student:\n    name: str\n    email: str\n    scores: list[float] = field(default_factory=list)\n    enrolled_at: datetime = field(default_factory=datetime.now)\n    _count: ClassVar[int] = 0  # class variable\n\n    def __post_init__(self):\n        if not self.email or '@' not in self.email:\n            raise ValueError(f\"Invalid email: {self.email}\")\n        Student._count += 1\n\n    # Computed property\n    @property\n    def average(self) -> float:\n        return sum(self.scores) / len(self.scores) if self.scores else 0.0\n\n    @property\n    def grade(self) -> str:\n        avg = self.average\n        return \"A\" if avg>=90 else \"B\" if avg>=80 else \"C\" if avg>=70 else \"F\"\n\n    # Alternative constructor\n    @classmethod\n    def from_dict(cls, data: dict) -> 'Student':\n        return cls(name=data['name'], email=data['email'])\n\n    @classmethod\n    def total(cls) -> int:\n        return cls._count\n\ns1 = Student(\"Alice\", \"alice@example.com\", [92, 88, 95])\ns2 = Student.from_dict({\"name\": \"Bob\", \"email\": \"bob@example.com\"})\ns2.scores = [75, 68, 71]\n\nprint(s1)              # auto __repr__\nprint(f\"{s1.name}: {s1.average:.1f} → {s1.grade}\")\nprint(f\"{s2.name}: {s2.average:.1f} → {s2.grade}\")\nprint(f\"Total students: {Student.total()}\")  # 2",
                            Output="Student(name='Alice', email='alice@example.com', scores=[92, 88, 95], ...)\nAlice: 91.7 → A\nBob: 71.3 → C\nTotal students: 2",
                            Explanation="@dataclass auto-generates __init__, __repr__, __eq__. field(default_factory=list) avoids the mutable default arg pitfall. @property makes average/grade computed on access. ClassVar marks class-level (not instance) variables." }
                    }
                },
                RichContentLibrary.PythonDecorators(),
            }
        },

        // ══════════════ DSA ════════════════════════════════════════════════════
        new TutorialCategory
        {
            Id = "dsa", Name = "DSA", Icon = "fa fa-project-diagram", IconColor = "#a78bfa",
            Description = "Arrays, Linked Lists, Trees, Graphs, DP, Sorting, Searching",
            Difficulty = "Intermediate", TopicCount = 6, HourEstimate = 120,
            GradientClass = "grad-dsa",
            Topics = new List<TutorialTopic>
            {
                new()
                {
                    Id = "arrays", Title = "Arrays & Strings",
                    CategoryId = "dsa", Difficulty = "Basic",
                    ReadMinutes = 12, Rating = 4.8, Views = 290000,
                    NextTopicId = "linkedlist",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="Arrays are contiguous memory blocks storing elements of the same type. They offer O(1) random access but O(n) insertion/deletion. Strings are essentially character arrays with special operations." },
                        new() { Type="image", NoteType="violet-visual", Content="fa fa-bars",
                            TableHeaders = new() { new[]{"Array in memory: [10][20][30][40][50] — each element at index 0..4, O(1) access by index"} } },
                        new() { Type="heading", Content="Time & Space Complexity" },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Operation","Array","ArrayList","Linked List"} },
                            TableRows = new()
                            {
                                new(){"Access by index","O(1)","O(1)","O(n)"},
                                new(){"Search (unsorted)","O(n)","O(n)","O(n)"},
                                new(){"Insert at end","O(1)*","O(1) amort.","O(1)"},
                                new(){"Insert at front","O(n)","O(n)","O(1)"},
                                new(){"Delete by index","O(n)","O(n)","O(n) to find"},
                                new(){"Space","O(n)","O(n)","O(n) + pointers"},
                            }
                        },
                        new() { Type="heading", Content="Common Array Patterns" },
                        new() { Type="paragraph", Content="• Two Pointers — left/right converging (e.g. Two Sum in sorted array)\n• Sliding Window — fixed or variable window over array (e.g. max sum subarray)\n• Prefix Sum — precompute cumulative sums for O(1) range queries\n• Kadane's Algorithm — maximum subarray sum in O(n)\n• Binary Search — O(log n) search in sorted array" },
                        new() { Type="note", NoteType="warning", Content="Off-by-one errors are the most common array bug. Always verify: is your loop 'i < n' or 'i <= n'? Is your last valid index n-1? Draw the array on paper with indices before coding." },
                    },
                    Examples = new()
                    {
                        new() { Title="Two Sum (HashMap O(n)) + Sliding Window", Language="java",
                            Code="import java.util.*;\n\npublic class ArrayPatterns {\n    // ── Two Sum: find pair summing to target ──\n    public static int[] twoSum(int[] nums, int target) {\n        Map<Integer, Integer> seen = new HashMap<>();\n        for (int i = 0; i < nums.length; i++) {\n            int complement = target - nums[i];\n            if (seen.containsKey(complement))\n                return new int[]{seen.get(complement), i};\n            seen.put(nums[i], i);\n        }\n        return new int[]{};\n    }\n\n    // ── Sliding Window: max sum of k-size subarray ──\n    public static int maxSumSubarray(int[] arr, int k) {\n        int windowSum = 0, maxSum = 0;\n        // Build first window\n        for (int i = 0; i < k; i++) windowSum += arr[i];\n        maxSum = windowSum;\n        // Slide: add next, remove first\n        for (int i = k; i < arr.length; i++) {\n            windowSum += arr[i] - arr[i - k];\n            maxSum = Math.max(maxSum, windowSum);\n        }\n        return maxSum;\n    }\n\n    // ── Kadane: maximum subarray sum ──\n    public static int maxSubarraySum(int[] arr) {\n        int maxSoFar = arr[0], maxEndingHere = arr[0];\n        for (int i = 1; i < arr.length; i++) {\n            maxEndingHere = Math.max(arr[i], maxEndingHere + arr[i]);\n            maxSoFar = Math.max(maxSoFar, maxEndingHere);\n        }\n        return maxSoFar;\n    }\n\n    public static void main(String[] args) {\n        System.out.println(Arrays.toString(twoSum(new int[]{2,7,11,15}, 9)));\n        System.out.println(maxSumSubarray(new int[]{1,3,7,1,2,8,3}, 3));\n        System.out.println(maxSubarraySum(new int[]{-2,1,-3,4,-1,2,1,-5,4}));\n    }\n}",
                            Output="[0, 1]\n17\n6",
                            Explanation="Two Sum HashMap: store num→index as we go; check if complement exists. O(n) time, O(n) space — beats the O(n²) nested loop approach. Sliding window: O(n) by adding the new element and removing the first — no inner loop. Kadane: at each step, either extend the existing subarray or start fresh." }
                    }
                },
                new()
                {
                    Id = "linkedlist", Title = "Linked Lists",
                    CategoryId = "dsa", Difficulty = "Intermediate",
                    ReadMinutes = 14, Rating = 4.7, Views = 215000,
                    PrevTopicId = "arrays", NextTopicId = "trees",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="A linked list stores elements in nodes where each node holds data + a pointer to the next node. Unlike arrays, nodes are scattered in memory. Insertion/deletion at head is O(1) but access by index is O(n)." },
                        new() { Type="diagram",
                            TableRows = new()
                            {
                                new(){"head →","[data|next] →","[data|next] →","[data|next] →","null"},
                                new(){"→"},
                                new(){"Singly Linked","→","Doubly Linked (prev + next)","→","Circular (tail → head)"},
                            }
                        },
                        new() { Type="heading", Content="Common Linked List Techniques" },
                        new() { Type="paragraph", Content="• Fast & Slow pointers (Floyd's) — detect cycles, find middle\n• Reverse a linked list — classic interview question\n• Merge sorted lists — merge sort foundation\n• Dummy head node — simplifies edge cases at head\n• Recursive solutions — natural for list traversal" },
                        new() { Type="note", NoteType="success", Content="The dummy head (sentinel) trick: create a 'dummy' node before the real head. This eliminates special cases for inserting/deleting at the beginning — your code treats all nodes uniformly." },
                    },
                    Examples = new()
                    {
                        new() { Title="Linked List: Reverse + Detect Cycle", Language="java",
                            Code="public class LinkedListProblems {\n    static class ListNode {\n        int val;\n        ListNode next;\n        ListNode(int val) { this.val = val; }\n    }\n\n    // ── Reverse a linked list (iterative) ──\n    // Time: O(n)  Space: O(1)\n    public ListNode reverse(ListNode head) {\n        ListNode prev = null, curr = head;\n        while (curr != null) {\n            ListNode next = curr.next; // save next\n            curr.next = prev;          // reverse pointer\n            prev = curr;               // advance prev\n            curr = next;               // advance curr\n        }\n        return prev; // new head\n    }\n\n    // ── Detect cycle — Floyd's algorithm ──\n    // Time: O(n)  Space: O(1)\n    public boolean hasCycle(ListNode head) {\n        ListNode slow = head, fast = head;\n        while (fast != null && fast.next != null) {\n            slow = slow.next;       // moves 1 step\n            fast = fast.next.next;  // moves 2 steps\n            if (slow == fast) return true; // they met!\n        }\n        return false;\n    }\n\n    // ── Find middle node ──\n    public ListNode findMiddle(ListNode head) {\n        ListNode slow = head, fast = head;\n        while (fast != null && fast.next != null) {\n            slow = slow.next;\n            fast = fast.next.next;\n        }\n        return slow; // slow is at middle\n    }\n}",
                            Output="Reverse: 1→2→3→null becomes 3→2→1→null\nhasCycle: true if fast ever catches slow\nfindMiddle: returns node at position n/2",
                            Explanation="Reverse: three pointers (prev, curr, next) repoint each link. Floyd's cycle detection: if there's a cycle, fast will eventually lap slow and meet it (like a circular track). Both are O(n) time, O(1) space — no extra data structures needed." }
                    }
                },
                new()
                {
                    Id = "trees", Title = "Binary Trees & BST",
                    CategoryId = "dsa", Difficulty = "Intermediate",
                    ReadMinutes = 16, Rating = 4.8, Views = 245000,
                    PrevTopicId = "linkedlist", NextTopicId = "graphs",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="A binary tree has nodes with at most 2 children. A Binary Search Tree (BST) maintains order: left subtree < node < right subtree. This enables O(log n) average search, insert, and delete." },
                        new() { Type="diagram",
                            TableRows = new()
                            {
                                new(){"","*Root: 50",""},
                                new(){"→"},
                                new(){"Left: 30 (< 50)","→","Right: 70 (> 50)"},
                                new(){"→"},
                                new(){"20, 40","→","","→","60, 80"},
                            }
                        },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Traversal","Order","Output (above tree)","Use Case"} },
                            TableRows = new()
                            {
                                new(){"Inorder","Left→Root→Right","20 30 40 50 60 70 80","Sorted output from BST"},
                                new(){"Preorder","Root→Left→Right","50 30 20 40 70 60 80","Copy/serialize tree"},
                                new(){"Postorder","Left→Right→Root","20 40 30 60 80 70 50","Delete tree, evaluate expressions"},
                                new(){"Level Order","BFS level by level","50 | 30 70 | 20 40 60 80","Shortest path, serialization"},
                            }
                        },
                        new() { Type="note", NoteType="warning", Content="BST worst case is O(n) — a 'degenerate' tree (sorted input) becomes a linked list. Use self-balancing BSTs like AVL or Red-Black Tree (Java's TreeMap) to guarantee O(log n). In interviews, always mention this trade-off." },
                    },
                    Examples = new()
                    {
                        new() { Title="Binary Tree — All 4 Traversals", Language="java",
                            Code="import java.util.*;\n\npublic class BinaryTree {\n    record TreeNode(int val, TreeNode left, TreeNode right) {\n        TreeNode(int val) { this(val, null, null); }\n    }\n\n    // Build BST from array\n    static TreeNode insert(TreeNode root, int val) {\n        if (root == null) return new TreeNode(val);\n        if (val < root.val()) return new TreeNode(root.val(), insert(root.left(), val), root.right());\n        return new TreeNode(root.val(), root.left(), insert(root.right(), val));\n    }\n\n    // 1. Inorder (recursive)\n    static void inorder(TreeNode node, List<Integer> result) {\n        if (node == null) return;\n        inorder(node.left(), result);\n        result.add(node.val());\n        inorder(node.right(), result);\n    }\n\n    // 2. Level order BFS\n    static List<List<Integer>> levelOrder(TreeNode root) {\n        List<List<Integer>> result = new ArrayList<>();\n        if (root == null) return result;\n        Queue<TreeNode> queue = new LinkedList<>();\n        queue.add(root);\n        while (!queue.isEmpty()) {\n            int size = queue.size();\n            List<Integer> level = new ArrayList<>();\n            for (int i = 0; i < size; i++) {\n                TreeNode node = queue.poll();\n                level.add(node.val());\n                if (node.left()  != null) queue.add(node.left());\n                if (node.right() != null) queue.add(node.right());\n            }\n            result.add(level);\n        }\n        return result;\n    }\n\n    public static void main(String[] args) {\n        int[] values = {50, 30, 70, 20, 40, 60, 80};\n        TreeNode root = null;\n        for (int v : values) root = insert(root, v);\n\n        List<Integer> inorderResult = new ArrayList<>();\n        inorder(root, inorderResult);\n        System.out.println(\"Inorder: \" + inorderResult);\n        System.out.println(\"Levels:  \" + levelOrder(root));\n    }\n}",
                            Output="Inorder: [20, 30, 40, 50, 60, 70, 80]\nLevels:  [[50], [30, 70], [20, 40, 60, 80]]",
                            Explanation="Inorder of a BST always gives sorted output — this is its defining property. Level order BFS uses a Queue: process all nodes at current level before going deeper. The 'size = queue.size()' trick separates levels correctly." }
                    }
                },
                new()
                {
                    Id = "graphs", Title = "Graphs — BFS & DFS",
                    CategoryId = "dsa", Difficulty = "Advanced",
                    ReadMinutes = 18, Rating = 4.8, Views = 198000,
                    PrevTopicId = "trees", NextTopicId = "dp",
                    Sections = new()
                    {
                        new() { Type="note", NoteType="info", Content="A graph is a set of vertices (nodes) connected by edges. Unlike trees, graphs can have cycles and multiple paths between nodes. Graphs model networks, maps, social connections, dependencies, and more." },
                        new() { Type="table",
                            TableHeaders = new() { new[]{"Representation","Space","Add Edge","Check Edge","Best For"} },
                            TableRows = new()
                            {
                                new(){"Adjacency List","O(V+E)","O(1)","O(degree)","Sparse graphs (most real-world)"},
                                new(){"Adjacency Matrix","O(V²)","O(1)","O(1)","Dense graphs, frequent edge checks"},
                                new(){"Edge List","O(E)","O(1)","O(E)","Sorting edges (Kruskal's MST)"},
                            }
                        },
                        new() { Type="heading", Content="BFS vs DFS" },
                        new() { Type="diagram",
                            TableRows = new()
                            {
                                new(){"BFS (Queue — Level by Level)","→","DFS (Stack/Recursion — Go Deep)"},
                                new(){"→"},
                                new(){"Shortest path (unweighted)","→","Detect cycles"},
                                new(){"Level-order problems","→","Topological sort"},
                                new(){"Social network distance","→","Connected components"},
                            }
                        },
                        new() { Type="note", NoteType="success", Content="For graph problems, always ask: directed or undirected? Weighted or unweighted? Can there be cycles? Has it multiple components? These determine which algorithm to use: BFS (shortest path), Dijkstra (weighted), DFS (cycles/topo sort), Union-Find (components)." },
                    },
                    Examples = new()
                    {
                        new() { Title="BFS Shortest Path + DFS Cycle Detection", Language="java",
                            Code="import java.util.*;\n\npublic class GraphAlgorithms {\n    // Adjacency list representation\n    private final Map<Integer, List<Integer>> adj = new HashMap<>();\n\n    void addEdge(int u, int v) {\n        adj.computeIfAbsent(u, k -> new ArrayList<>()).add(v);\n        adj.computeIfAbsent(v, k -> new ArrayList<>()).add(u);\n    }\n\n    // BFS: shortest path from src to dst (unweighted)\n    int shortestPath(int src, int dst) {\n        if (src == dst) return 0;\n        Queue<Integer> queue = new LinkedList<>();\n        Set<Integer>   visited = new HashSet<>();\n        queue.add(src); visited.add(src);\n        int distance = 0;\n        while (!queue.isEmpty()) {\n            distance++;\n            int size = queue.size();\n            for (int i = 0; i < size; i++) {\n                int node = queue.poll();\n                for (int neighbor : adj.getOrDefault(node, List.of())) {\n                    if (neighbor == dst) return distance;\n                    if (!visited.contains(neighbor)) {\n                        visited.add(neighbor);\n                        queue.add(neighbor);\n                    }\n                }\n            }\n        }\n        return -1; // unreachable\n    }\n\n    // DFS: detect cycle in undirected graph\n    boolean hasCycle() {\n        Set<Integer> visited = new HashSet<>();\n        for (int node : adj.keySet())\n            if (!visited.contains(node))\n                if (dfs(node, -1, visited)) return true;\n        return false;\n    }\n\n    private boolean dfs(int node, int parent, Set<Integer> visited) {\n        visited.add(node);\n        for (int neighbor : adj.getOrDefault(node, List.of())) {\n            if (!visited.contains(neighbor)) {\n                if (dfs(neighbor, node, visited)) return true;\n            } else if (neighbor != parent) {\n                return true; // back edge = cycle\n            }\n        }\n        return false;\n    }\n\n    public static void main(String[] args) {\n        GraphAlgorithms g = new GraphAlgorithms();\n        g.addEdge(1, 2); g.addEdge(2, 3);\n        g.addEdge(3, 4); g.addEdge(4, 5);\n        System.out.println(\"Shortest 1→5: \" + g.shortestPath(1, 5));\n        System.out.println(\"Has cycle: \" + g.hasCycle());\n        g.addEdge(5, 1); // create a cycle\n        System.out.println(\"Has cycle now: \" + g.hasCycle());\n    }\n}",
                            Output="Shortest 1→5: 4\nHas cycle: false\nHas cycle now: true",
                            Explanation="BFS level-by-level guarantees shortest path in unweighted graphs. The 'size = queue.size()' trick processes one level at a time. DFS cycle detection: if we visit an already-visited neighbor that isn't our parent, we found a back edge = cycle." }
                    }
                },
                RichContentLibrary.DsaDynamicProgramming(),
            }
        },
    };

    private List<LearningPath> SeedPaths() => new()
    {
        new() { Id="dotnet", Title=".NET Full Stack", Icon="fa fa-fire", Color="#6366f1",
            Description="From C# basics to deploying Blazor apps on Azure", Modules=24, Hours=80, Difficulty="Intermediate",
            Steps=new(){"C# Basics","ASP.NET Core","Blazor","Entity Framework","Azure Deploy"} },
        new() { Id="java-backend", Title="Java Backend", Icon="fab fa-java", Color="#f59e0b",
            Description="Build enterprise REST APIs with Spring Boot", Modules=20, Hours=70, Difficulty="Intermediate",
            Steps=new(){"Java Core","OOP & Design","Spring Boot","REST APIs","Microservices"} },
        new() { Id="python-ml", Title="Python & ML", Icon="fab fa-python", Color="#3b82f6",
            Description="From Python fundamentals to machine learning models", Modules=28, Hours=100, Difficulty="Advanced",
            Steps=new(){"Python Basics","NumPy/Pandas","Scikit-Learn","Deep Learning","Deploy"} },
        new() { Id="dsa-mastery", Title="DSA Mastery", Icon="fa fa-project-diagram", Color="#a78bfa",
            Description="Crack coding interviews with complete DSA preparation", Modules=32, Hours=120, Difficulty="Advanced",
            Steps=new(){"Arrays & Strings","Trees & Graphs","DP","Greedy","300 Problems"} },
    };
}
