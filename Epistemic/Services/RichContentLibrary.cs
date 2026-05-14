using Epistemic.Models;

namespace Epistemic.Services;

public static class RichContentLibrary
{
    // ══════════════════════════════════════════════════════════════
    //  JAVA TOPICS
    // ══════════════════════════════════════════════════════════════

    public static TutorialTopic JavaInheritance() => new()
    {
        Id = "inheritance", Title = "Inheritance in Java", CategoryId = "java",
        Difficulty = "Intermediate", ReadMinutes = 14, Rating = 4.9, Views = 285000,
        PrevTopicId = "oop", NextTopicId = "polymorphism",
        Sections = new()
        {
            new() { Type="image", NoteType="java-visual",
                Content="fab fa-java",
                TableHeaders = new(){ new[]{"Inheritance — IS-A Relationship between classes"} } },
            new() { Type="note", NoteType="info",
                Content="Inheritance is the mechanism by which one class acquires the properties and methods of another. The child class IS-A type of the parent class. It promotes code reuse and establishes hierarchical relationships." },
            new() { Type="paragraph",
                Content="In Java, inheritance uses the 'extends' keyword. Java supports single inheritance for classes (one parent only), but a class can implement multiple interfaces. Every class implicitly extends Object — the root of all Java classes." },
            new() { Type="heading", Content="Java Inheritance Hierarchy" },
            new() { Type="diagram",
                TableRows = new(){
                    new(){"*Object (root of all)"},
                    new(){"→"},
                    new(){"Animal (parent/superclass)"},
                    new(){"→"},
                    new(){"Dog extends Animal", "→", "Cat extends Animal", "→", "Bird extends Animal"},
                }
            },
            new() { Type="heading", Content="Types of Inheritance in Java" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Type","Description","Java Support"} },
                TableRows = new(){
                    new(){"Single","Class B extends Class A","✅ Yes"},
                    new(){"Multilevel","C extends B extends A","✅ Yes"},
                    new(){"Hierarchical","B, C, D all extend A","✅ Yes"},
                    new(){"Multiple (class)","Class extends two classes","❌ Not allowed"},
                    new(){"Multiple (interface)","Class implements multiple interfaces","✅ Yes"},
                }
            },
            new() { Type="heading", Content="Key Keywords" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Keyword","Purpose","Example"} },
                TableRows = new(){
                    new(){"extends","Inherit from a class","class Dog extends Animal"},
                    new(){"super()","Call parent constructor","super(name, age)"},
                    new(){"super.method()","Call parent method","super.sound()"},
                    new(){"@Override","Marks method as overriding parent","@Override public String sound()"},
                    new(){"final class","Prevents inheritance","final class String"},
                    new(){"abstract","Forces child to implement","abstract double area()"},
                }
            },
            new() { Type="note", NoteType="success",
                Content="Rule: Always use @Override when overriding a method. If you accidentally misspell the method name, the compiler catches it. Without @Override, you'd silently create a NEW method instead of overriding." },
            new() { Type="heading", Content="Method Overriding vs Overloading" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Feature","Overriding","Overloading"} },
                TableRows = new(){
                    new(){"Definition","Redefine parent method in child","Multiple methods with same name, different params"},
                    new(){"Inheritance","Required (child class)","Not required (same class)"},
                    new(){"Return type","Must be same or covariant","Can be different"},
                    new(){"Binding","Runtime (dynamic dispatch)","Compile-time (static)"},
                    new(){"Annotation","@Override recommended","No annotation"},
                }
            },
        },
        Examples = new()
        {
            new() { Title="Single Inheritance – Animal → Dog", Language="java",
                Code = @"// Parent class (superclass)
public class Animal {
    protected String name;
    protected int age;

    public Animal(String name, int age) {
        this.name = name;
        this.age = age;
    }

    public String sound() {
        return ""Some generic sound"";
    }

    public String describe() {
        return name + "" (age "" + age + "")"";
    }
}

// Child class (subclass)
public class Dog extends Animal {
    private String breed;

    public Dog(String name, int age, String breed) {
        super(name, age);  // Must call parent constructor first
        this.breed = breed;
    }

    @Override
    public String sound() {
        return ""Woof! Woof!"";  // Override parent behaviour
    }

    @Override
    public String describe() {
        return super.describe() + "" - "" + breed;  // Extend parent
    }

    public void fetch() {
        System.out.println(name + "" fetches the ball!"");
    }
}

// Main class
public class Main {
    public static void main(String[] args) {
        Dog dog = new Dog(""Buddy"", 3, ""Labrador"");
        System.out.println(dog.sound());
        System.out.println(dog.describe());
        dog.fetch();

        // Polymorphism — Animal reference holds Dog object
        Animal a = new Dog(""Max"", 5, ""Poodle"");
        System.out.println(a.sound());  // Calls Dog's sound()
    }
}",
                Output = "Woof! Woof!\nBuddy (age 3) - Labrador\nBuddy fetches the ball!\nWoof! Woof!",
                Explanation = "super(name, age) calls the Animal constructor. @Override tells the compiler to verify we're overriding. super.describe() reuses the parent method and we extend its output. Polymorphism: Animal reference a still calls Dog's overridden method at runtime." },

            new() { Title="Abstract Class – Shape Hierarchy", Language="java",
                Code = @"// Abstract class — blueprint, cannot be instantiated directly
public abstract class Shape {
    protected String color;

    public Shape(String color) {
        this.color = color;
    }

    // Abstract methods — every child MUST implement
    public abstract double area();
    public abstract double perimeter();

    // Concrete method — shared by all children
    public void describe() {
        System.out.printf(""%s %s → area: %.2f, perimeter: %.2f%n"",
            color, getClass().getSimpleName(), area(), perimeter());
    }
}

public class Circle extends Shape {
    private double radius;
    public Circle(String color, double radius) {
        super(color);
        this.radius = radius;
    }
    @Override public double area()      { return Math.PI * radius * radius; }
    @Override public double perimeter() { return 2 * Math.PI * radius; }
}

public class Rectangle extends Shape {
    private double width, height;
    public Rectangle(String color, double w, double h) {
        super(color); this.width = w; this.height = h;
    }
    @Override public double area()      { return width * height; }
    @Override public double perimeter() { return 2 * (width + height); }
}

public class Main {
    public static void main(String[] args) {
        Shape[] shapes = {
            new Circle(""Red"", 5.0),
            new Rectangle(""Blue"", 4.0, 6.0),
            new Circle(""Green"", 3.0)
        };
        for (Shape s : shapes) {
            s.describe();  // Polymorphic call
        }
    }
}",
                Output = "Red Circle → area: 78.54, perimeter: 31.42\nBlue Rectangle → area: 24.00, perimeter: 20.00\nGreen Circle → area: 28.27, perimeter: 18.85",
                Explanation = "Abstract classes enforce a contract. Shape cannot be instantiated directly (new Shape() is a compile error). Circle and Rectangle must implement area() and perimeter() or they too must be abstract. The describe() method is inherited and works polymorphically for all shapes." }
        }
    };

    public static TutorialTopic JavaPolymorphism() => new()
    {
        Id = "polymorphism", Title = "Polymorphism in Java", CategoryId = "java",
        Difficulty = "Intermediate", ReadMinutes = 12, Rating = 4.8, Views = 260000,
        PrevTopicId = "inheritance", NextTopicId = "exceptions",
        Sections = new()
        {
            new() { Type="note", NoteType="info",
                Content="Polymorphism means 'many forms'. In Java, the same method name can behave differently based on the object it's called on. There are two types: Compile-time (method overloading) and Runtime (method overriding + dynamic dispatch)." },
            new() { Type="heading", Content="Runtime Polymorphism — How it Works" },
            new() { Type="diagram",
                TableRows = new(){
                    new(){"Animal a = new Dog()", "→", "Reference is Animal type"},
                    new(){"→"},
                    new(){"a.sound() is called"},
                    new(){"→"},
                    new(){"JVM checks actual object type at runtime"},
                    new(){"→"},
                    new(){"*Dog.sound() executes (not Animal.sound())"},
                }
            },
            new() { Type="heading", Content="Types of Polymorphism" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Type","When Resolved","Mechanism","Example"} },
                TableRows = new(){
                    new(){"Compile-time","At compile time","Method Overloading","print(int), print(String)"},
                    new(){"Runtime","At runtime","Method Overriding + Dynamic Dispatch","Animal a = new Dog(); a.sound()"},
                }
            },
            new() { Type="note", NoteType="success",
                Content="instanceof check: Before casting a parent reference to a child type, always check with instanceof to avoid ClassCastException. Pattern: if (animal instanceof Dog dog) { dog.fetch(); }" },
        },
        Examples = new()
        {
            new() { Title="Runtime Polymorphism Demo", Language="java",
                Code = @"public class PolymorphismDemo {

    // Method Overloading (Compile-time polymorphism)
    static void display(int x)    { System.out.println(""int: "" + x); }
    static void display(double x) { System.out.println(""double: "" + x); }
    static void display(String x) { System.out.println(""String: "" + x); }

    public static void main(String[] args) {
        // 1. Compile-time polymorphism
        display(42);       // int: 42
        display(3.14);     // double: 3.14
        display(""Hello""); // String: Hello

        // 2. Runtime polymorphism
        Animal[] animals = {
            new Dog(""Buddy""),
            new Cat(""Whiskers""),
            new Bird(""Tweety"")
        };

        for (Animal animal : animals) {
            // Which sound() runs is determined at RUNTIME
            System.out.println(animal.getName() + "" says: "" + animal.sound());
        }

        // 3. instanceof with pattern matching (Java 16+)
        Animal a = new Dog(""Rex"");
        if (a instanceof Dog dog) {
            dog.fetch();  // Safe — no ClassCastException
        }
    }
}

class Animal {
    private String name;
    Animal(String name) { this.name = name; }
    String getName()    { return name; }
    String sound()      { return ""...""; }
}
class Dog  extends Animal { Dog(String n) {super(n);}  @Override String sound() {return ""Woof!"";} void fetch(){System.out.println(getName()+""fetches!"");} }
class Cat  extends Animal { Cat(String n) {super(n);}  @Override String sound() {return ""Meow!"";} }
class Bird extends Animal { Bird(String n){super(n);}  @Override String sound() {return ""Tweet!"";} }",
                Output = "int: 42\ndouble: 3.14\nString: Hello\nBuddy says: Woof!\nWhiskers says: Meow!\nTweety says: Tweet!\nRex fetches!",
                Explanation = "Compile-time: the compiler picks the right display() based on argument type. Runtime: the JVM picks the right sound() based on the actual object type at execution time, not the reference type." }
        }
    };

    public static TutorialTopic JavaExceptions() => new()
    {
        Id = "exceptions", Title = "Exception Handling in Java", CategoryId = "java",
        Difficulty = "Intermediate", ReadMinutes = 13, Rating = 4.8, Views = 310000,
        PrevTopicId = "polymorphism", NextTopicId = "collections",
        Sections = new()
        {
            new() { Type="note", NoteType="info",
                Content="An exception is an event that disrupts the normal flow of a program. Java's exception handling (try-catch-finally) lets you gracefully handle errors instead of crashing. The exception hierarchy starts with Throwable." },
            new() { Type="heading", Content="Exception Class Hierarchy" },
            new() { Type="diagram",
                TableRows = new(){
                    new(){"*Throwable"},
                    new(){"→"},
                    new(){"Error (JVM errors — don't catch)", "→", "*Exception (your concern)"},
                    new(){"→"},
                    new(){"RuntimeException (Unchecked)", "→", "Checked Exceptions"},
                    new(){"→"},
                    new(){"NullPointerException, ArrayIndexOutOfBounds", "→", "IOException, SQLException"},
                }
            },
            new() { Type="heading", Content="Checked vs Unchecked Exceptions" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Type","Must Handle?","Common Examples","When"} },
                TableRows = new(){
                    new(){"Checked","Yes — compile error if not","IOException, SQLException, FileNotFoundException","External resources — files, DB, network"},
                    new(){"Unchecked (RuntimeException)","No — optional","NullPointerException, ArrayIndexOutOfBounds, IllegalArgument","Programming bugs — null refs, bad indices"},
                    new(){"Error","No — usually fatal","OutOfMemoryError, StackOverflowError","JVM-level problems"},
                }
            },
            new() { Type="heading", Content="try-catch-finally-throw Keywords" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Keyword","Purpose"} },
                TableRows = new(){
                    new(){"try","Wrap code that might throw an exception"},
                    new(){"catch(ExType e)","Handle a specific exception type"},
                    new(){"finally","Always runs — use for cleanup (close resources)"},
                    new(){"throw","Manually throw an exception: throw new IllegalArgumentException('msg')"},
                    new(){"throws","Declare method may throw: void read() throws IOException"},
                    new(){"try-with-resources","Auto-close Closeable resources (Java 7+)"},
                }
            },
            new() { Type="note", NoteType="warning",
                Content="Never catch Exception or Throwable blindly — you'll hide bugs. Catch the most specific exception first. Finally block always runs even if exception is thrown or return is executed in try/catch." },
        },
        Examples = new()
        {
            new() { Title="Exception Handling – Complete Examples", Language="java",
                Code = @"import java.io.*;
import java.util.*;

public class ExceptionDemo {

    // Custom exception
    static class AgeValidationException extends RuntimeException {
        public AgeValidationException(String msg) { super(msg); }
    }

    // Method that throws checked exception
    static String readFile(String path) throws IOException {
        try (BufferedReader br = new BufferedReader(new FileReader(path))) {
            return br.readLine();  // Auto-closes with try-with-resources
        }
    }

    // Method that validates and throws custom exception
    static void setAge(int age) {
        if (age < 0 || age > 150) {
            throw new AgeValidationException(
                ""Invalid age: "" + age + "". Must be 0-150."");
        }
        System.out.println(""Age set to: "" + age);
    }

    public static void main(String[] args) {
        // 1. Basic try-catch-finally
        try {
            int[] arr = {1, 2, 3};
            System.out.println(arr[5]);  // throws ArrayIndexOutOfBoundsException
        } catch (ArrayIndexOutOfBoundsException e) {
            System.out.println(""Caught: "" + e.getMessage());
        } finally {
            System.out.println(""Finally always runs"");
        }

        // 2. Multiple catch blocks
        try {
            String s = null;
            s.length();  // NullPointerException
        } catch (NullPointerException e) {
            System.out.println(""Null pointer: "" + e.getClass().getSimpleName());
        } catch (Exception e) {
            System.out.println(""General: "" + e.getMessage());
        }

        // 3. Custom exception
        try {
            setAge(25);    // OK
            setAge(-5);    // Throws AgeValidationException
        } catch (AgeValidationException e) {
            System.out.println(""Validation error: "" + e.getMessage());
        }

        // 4. Checked exception with throws
        try {
            String content = readFile(""test.txt"");
        } catch (IOException e) {
            System.out.println(""File error: "" + e.getMessage());
        }
    }
}",
                Output = "Caught: Index 5 out of bounds for length 3\nFinally always runs\nNull pointer: NullPointerException\nAge set to: 25\nValidation error: Invalid age: -5. Must be 0-150.\nFile error: test.txt (No such file or directory)",
                Explanation = "try-with-resources auto-closes the BufferedReader. Multiple catch blocks from most specific to most general. Custom exceptions extend RuntimeException (unchecked) or Exception (checked). Finally always runs — perfect for cleanup even when exceptions occur." }
        }
    };

    public static TutorialTopic JavaStreams() => new()
    {
        Id = "streams", Title = "Java Streams & Lambdas", CategoryId = "java",
        Difficulty = "Advanced", ReadMinutes = 20, Rating = 4.9, Views = 340000,
        PrevTopicId = "collections",
        Sections = new()
        {
            new() { Type="note", NoteType="info",
                Content="Introduced in Java 8, the Stream API lets you process collections declaratively using a pipeline of operations. Lambda expressions (n -> n*2) are anonymous functions that enable functional-style programming." },
            new() { Type="heading", Content="Stream Pipeline Architecture" },
            new() { Type="diagram",
                TableRows = new(){
                    new(){"*Source","→","Intermediate Ops (lazy)","→","*Terminal Op"},
                    new(){"→"},
                    new(){"List/Array/Stream.of()", "→", "filter() map() sorted() distinct()", "→", "collect() count() reduce()"},
                }
            },
            new() { Type="heading", Content="Lambda Expression Syntax" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Syntax","Meaning","Example"} },
                TableRows = new(){
                    new(){"() -> expr","No params","() -> System.out.println(\"hi\")"},
                    new(){"x -> expr","One param","x -> x * 2"},
                    new(){"(x,y) -> expr","Two params","(a,b) -> a + b"},
                    new(){"x -> { stmts; }","Block body","x -> { int y=x*2; return y; }"},
                    new(){"Class::method","Method reference","String::toUpperCase"},
                }
            },
            new() { Type="heading", Content="Stream Operations Reference" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Operation","Type","Returns","Example"} },
                TableRows = new(){
                    new(){"filter(pred)","Intermediate","Stream<T>","filter(n -> n > 0)"},
                    new(){"map(func)","Intermediate","Stream<R>","map(String::toUpperCase)"},
                    new(){"flatMap(func)","Intermediate","Stream<R>","flatMap(List::stream)"},
                    new(){"sorted()","Intermediate","Stream<T>","sorted(Comparator.reverseOrder())"},
                    new(){"distinct()","Intermediate","Stream<T>","distinct()"},
                    new(){"limit(n)","Intermediate","Stream<T>","limit(10)"},
                    new(){"peek(action)","Intermediate","Stream<T>","peek(System.out::println)"},
                    new(){"collect(col)","Terminal","R","collect(Collectors.toList())"},
                    new(){"count()","Terminal","long","count()"},
                    new(){"reduce(id,acc)","Terminal","T","reduce(0, Integer::sum)"},
                    new(){"findFirst()","Terminal","Optional<T>","findFirst()"},
                    new(){"anyMatch(pred)","Terminal","boolean","anyMatch(s -> s.isEmpty())"},
                    new(){"groupingBy(f)","Collector","Map<K,List<T>>","Collectors.groupingBy(Student::getDept)"},
                }
            },
            new() { Type="note", NoteType="warning",
                Content="Streams are lazy — intermediate operations only execute when a terminal operation is called. A stream can only be consumed ONCE. Calling a terminal operation twice throws IllegalStateException." },
        },
        Examples = new()
        {
            new() { Title="Stream API – Complete Practical Examples", Language="java",
                Code = @"import java.util.*;
import java.util.stream.*;

public class StreamMastery {
    record Student(String name, int score, String dept, String city) {}

    public static void main(String[] args) {
        List<Student> students = List.of(
            new Student(""Alice"",  92, ""CS"",  ""Mumbai""),
            new Student(""Bob"",    75, ""IT"",  ""Delhi""),
            new Student(""Carol"",  88, ""CS"",  ""Mumbai""),
            new Student(""David"",  61, ""IT"",  ""Chennai""),
            new Student(""Eve"",    95, ""CS"",  ""Delhi""),
            new Student(""Frank"",  83, ""IT"",  ""Mumbai"")
        );

        // 1. Filter + Map + Collect
        List<String> topCS = students.stream()
            .filter(s -> s.dept().equals(""CS"") && s.score() >= 85)
            .map(Student::name)
            .sorted()
            .collect(Collectors.toList());
        System.out.println(""Top CS: "" + topCS);

        // 2. Statistics
        IntSummaryStatistics stats = students.stream()
            .mapToInt(Student::score)
            .summaryStatistics();
        System.out.printf(""Avg: %.1f, Min: %d, Max: %d%n"",
            stats.getAverage(), stats.getMin(), stats.getMax());

        // 3. Group by department
        Map<String, Double> avgByDept = students.stream()
            .collect(Collectors.groupingBy(
                Student::dept,
                Collectors.averagingInt(Student::score)));
        avgByDept.forEach((dept, avg) ->
            System.out.printf(""%s avg: %.1f%n"", dept, avg));

        // 4. Partition by score threshold
        Map<Boolean, List<Student>> partitioned = students.stream()
            .collect(Collectors.partitioningBy(s -> s.score() >= 80));
        System.out.println(""Pass count: "" + partitioned.get(true).size());
        System.out.println(""Fail count: "" + partitioned.get(false).size());

        // 5. Find top scorer per department
        students.stream()
            .collect(Collectors.groupingBy(Student::dept,
                Collectors.maxBy(Comparator.comparingInt(Student::score))))
            .forEach((dept, top) ->
                top.ifPresent(s ->
                    System.out.println(dept + "" top: "" + s.name() + "" ("" + s.score() + "")"")));

        // 6. Joining names as string
        String allNames = students.stream()
            .map(Student::name)
            .collect(Collectors.joining("", "", ""["", ""]""));
        System.out.println(allNames);
    }
}",
                Output = "Top CS: [Alice, Carol, Eve]\nAvg: 82.3, Min: 61, Max: 95\nCS avg: 91.7\nIT avg: 73.0\nPass count: 4\nFail count: 2\nCS top: Eve (95)\nIT top: Frank (83)\n[Alice, Bob, Carol, David, Eve, Frank]",
                Explanation = "groupingBy + averagingInt creates a Map<String,Double>. partitioningBy splits into true/false map. maxBy inside groupingBy finds the top student per department. Collectors.joining creates a formatted string from stream elements." }
        }
    };

    // ══════════════════════════════════════════════════════════════
    //  C# TOPICS
    // ══════════════════════════════════════════════════════════════

    public static TutorialTopic CSharpGenerics() => new()
    {
        Id = "generics", Title = "Generics in C#", CategoryId = "csharp",
        Difficulty = "Intermediate", ReadMinutes = 12, Rating = 4.8, Views = 198000,
        PrevTopicId = "linq", NextTopicId = "async",
        Sections = new()
        {
            new() { Type="note", NoteType="info",
                Content="Generics allow writing type-safe, reusable code without performance overhead. Instead of object (which requires boxing/casting), use T to represent any type determined at compile time." },
            new() { Type="heading", Content="Why Generics?" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Without Generics","With Generics"} },
                TableRows = new(){
                    new(){"List items = new ArrayList()","List<Student> items = new List<Student>()"},
                    new(){"Student s = (Student)items[0]  // Cast required","Student s = items[0]  // No cast needed"},
                    new(){"No compile-time type safety","Compile-time type safety"},
                    new(){"Boxing/unboxing for value types (slow)","No boxing — type resolved at compile time"},
                    new(){"Runtime ClassCastException risk","Type errors caught at compile time"},
                }
            },
            new() { Type="heading", Content="Generic Constraints (where T : ...)" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Constraint","Syntax","Meaning"} },
                TableRows = new(){
                    new(){"Reference type","where T : class","T must be a class (reference type)"},
                    new(){"Value type","where T : struct","T must be a struct (value type)"},
                    new(){"Has parameterless constructor","where T : new()","Can do: new T()"},
                    new(){"Inherit from base","where T : Animal","T must extend Animal"},
                    new(){"Implement interface","where T : IComparable<T>","T must implement IComparable"},
                    new(){"Multiple constraints","where T : class, IDisposable, new()","Combine with comma"},
                    new(){"Notnull","where T : notnull","T cannot be null (C# 8+)"},
                }
            },
            new() { Type="note", NoteType="success",
                Content="Built-in generic types you use every day: List<T>, Dictionary<TKey,TValue>, Queue<T>, Stack<T>, IEnumerable<T>, Task<T>, Nullable<T> (T?), Func<T,TResult>, Action<T>." },
        },
        Examples = new()
        {
            new() { Title="Generic Repository Pattern", Language="csharp",
                Code = @"// Generic interface
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}

// Generic base repository
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly DbContext _db;
    protected readonly DbSet<T> _set;

    public Repository(DbContext db)
    {
        _db  = db;
        _set = db.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id)
        => await _set.FindAsync(id);

    public async Task<IEnumerable<T>> GetAllAsync()
        => await _set.ToListAsync();

    public async Task AddAsync(T entity)
    {
        await _set.AddAsync(entity);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        _set.Update(entity);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _set.Remove(entity);
            await _db.SaveChangesAsync();
        }
    }
}

// Specific repositories — no code duplication!
public class TutorialRepository : Repository<Tutorial>
{
    public TutorialRepository(AppDbContext db) : base(db) { }

    // Add Tutorial-specific methods
    public async Task<IEnumerable<Tutorial>> GetByCategoryAsync(string catId)
        => await _set.Where(t => t.CategoryId == catId).ToListAsync();
}

public class UserRepository : Repository<User>
{
    public UserRepository(AppDbContext db) : base(db) { }

    public async Task<User?> GetByEmailAsync(string email)
        => await _set.FirstOrDefaultAsync(u => u.Email == email);
}

// Generic method with constraint
public static T Max<T>(T a, T b) where T : IComparable<T>
    => a.CompareTo(b) >= 0 ? a : b;

// Usage
Console.WriteLine(Max(42, 99));            // 99
Console.WriteLine(Max(""apple"", ""mango"")); // mango
Console.WriteLine(Max(3.14, 2.71));        // 3.14",
                Output = "99\nmango\n3.14",
                Explanation = "One generic Repository<T> serves Tutorial, User, and any other entity. TutorialRepository adds category filtering without rewriting CRUD. Max<T> works for any type implementing IComparable — compiler enforces CompareTo() availability." }
        }
    };

    public static TutorialTopic CSharpAsync() => new()
    {
        Id = "async", Title = "Async / Await in C#", CategoryId = "csharp",
        Difficulty = "Advanced", ReadMinutes = 16, Rating = 4.9, Views = 245000,
        PrevTopicId = "generics",
        Sections = new()
        {
            new() { Type="note", NoteType="info",
                Content="async/await makes asynchronous code look and behave like synchronous code — no callbacks, no complex threading. The async keyword marks a method as asynchronous. await suspends execution until the awaited Task completes without blocking the thread." },
            new() { Type="heading", Content="Sync vs Async — Thread Comparison" },
            new() { Type="diagram",
                TableRows = new(){
                    new(){"*SYNCHRONOUS","→","Thread BLOCKED waiting for I/O","→","Wasted CPU time"},
                    new(){"→"},
                    new(){"*ASYNCHRONOUS","→","Thread returns to pool while waiting","→","Serves other requests"},
                }
            },
            new() { Type="heading", Content="Task Return Types" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Return Type","Use When","Example"} },
                TableRows = new(){
                    new(){"Task","Async with no return value","async Task SaveAsync()"},
                    new(){"Task<T>","Async with return value","async Task<User> GetUserAsync(int id)"},
                    new(){"ValueTask<T>","Hot path — often completes synchronously","async ValueTask<int> ReadAsync()"},
                    new(){"void","Event handlers only (avoid!)","async void Button_Click(...)"},
                    new(){"IAsyncEnumerable<T>","Async stream of items (C# 8+)","async IAsyncEnumerable<Item> StreamAsync()"},
                }
            },
            new() { Type="heading", Content="Common Async Patterns" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Pattern","Code","Use For"} },
                TableRows = new(){
                    new(){"Sequential","var a = await Op1(); var b = await Op2(a);","When Op2 depends on Op1"},
                    new(){"Parallel","await Task.WhenAll(t1, t2, t3)","Independent operations"},
                    new(){"First completed","await Task.WhenAny(t1, t2)","Race — use fastest result"},
                    new(){"Timeout","await Task.WhenAny(op, Task.Delay(5000))","Prevent hanging forever"},
                    new(){"Cancellation","await op(cancellationToken)","Allow user to cancel"},
                }
            },
            new() { Type="note", NoteType="warning",
                Content="Deadlock trap: Never call .Result or .Wait() on a Task in async code — it causes deadlocks in ASP.NET and Blazor Server. Always await Tasks. If you need sync-over-async, use Task.Run(() => ...) carefully." },
        },
        Examples = new()
        {
            new() { Title="Async Patterns – Sequential, Parallel, Cancellation", Language="csharp",
                Code = @"using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

public class AsyncPatternsDemo
{
    private static readonly HttpClient _client = new();

    // 1. Basic async/await
    public async Task<string> FetchAsync(string url)
    {
        var response = await _client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    // 2. Sequential — each awaits the previous
    public async Task<(string user, string posts)> GetUserDataAsync(int userId)
    {
        string user  = await FetchAsync($""/api/users/{userId}"");
        string posts = await FetchAsync($""/api/users/{userId}/posts""); // waits for user
        return (user, posts);
    }

    // 3. Parallel — all start together, wait for all
    public async Task<string[]> FetchMultipleAsync(string[] urls)
    {
        var tasks   = urls.Select(url => FetchAsync(url));
        var results = await Task.WhenAll(tasks); // All run concurrently!
        return results;
    }

    // 4. With timeout and cancellation
    public async Task<string?> FetchWithTimeoutAsync(
        string url,
        TimeSpan timeout,
        CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(timeout);

        try
        {
            return await FetchAsync(url);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine(""Request timed out or cancelled"");
            return null;
        }
    }

    // 5. Async stream (C# 8+)
    public async IAsyncEnumerable<int> CountAsync(
        int from, int to,
        [System.Runtime.CompilerServices.EnumeratorCancellation]
        CancellationToken ct = default)
    {
        for (int i = from; i <= to; i++)
        {
            await Task.Delay(100, ct); // Simulate async work
            yield return i;
        }
    }

    // 6. ConfigureAwait — avoid context capture in libraries
    public async Task<string> LibraryMethodAsync()
    {
        var data = await FetchAsync(""/api/data"")
                         .ConfigureAwait(false); // Don't capture sync context
        return data.ToUpper();
    }
}

// Usage in a Blazor component or controller:
// var data = await FetchMultipleAsync(new[]{ url1, url2, url3 });
// // All 3 fetched in parallel — much faster than sequential!",
                Output = "// Sequential: waits url1, then url2 (total = t1 + t2)\n// Parallel: runs url1 + url2 + url3 together (total = max(t1,t2,t3))\n// 3x speedup for independent network calls",
                Explanation = "Task.WhenAll starts all tasks simultaneously — if each takes 1 second, WhenAll takes ~1 second total (not 3). CancellationToken lets users cancel operations. IAsyncEnumerable yields items one by one as they're ready — perfect for streaming." }
        }
    };

    // ══════════════════════════════════════════════════════════════
    //  BLAZOR TOPICS
    // ══════════════════════════════════════════════════════════════

    public static TutorialTopic BlazorForms() => new()
    {
        Id = "forms", Title = "Forms & Validation in Blazor", CategoryId = "blazor",
        Difficulty = "Intermediate", ReadMinutes = 16, Rating = 4.9, Views = 132000,
        PrevTopicId = "routing",
        Sections = new()
        {
            new() { Type="note", NoteType="info",
                Content="Blazor's built-in form system uses EditForm, DataAnnotationsValidator, and ValidationMessage components. Add [Required], [EmailAddress], [Range] etc. to your model and validation is automatic — no JavaScript needed." },
            new() { Type="heading", Content="Blazor Form Components" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Component","HTML Equivalent","Purpose"} },
                TableRows = new(){
                    new(){"EditForm","form","Wrapper providing EditContext and OnSubmit events"},
                    new(){"InputText","input type=text","Two-way bound text input"},
                    new(){"InputNumber<T>","input type=number","Two-way bound numeric input"},
                    new(){"InputDate<T>","input type=date","Two-way bound date picker"},
                    new(){"InputSelect<T>","select","Two-way bound dropdown"},
                    new(){"InputCheckbox","input type=checkbox","Two-way bound boolean"},
                    new(){"InputTextArea","textarea","Multi-line text"},
                    new(){"InputFile","input type=file","File upload handling"},
                    new(){"DataAnnotationsValidator","—","Reads [Required] etc. from model"},
                    new(){"ValidationMessage","span","Shows error for one field"},
                    new(){"ValidationSummary","ul","Shows all validation errors"},
                }
            },
            new() { Type="heading", Content="Data Annotation Attributes" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Attribute","Usage","Error Message"} },
                TableRows = new(){
                    new(){"[Required]","Must not be null/empty","'Name' is required"},
                    new(){"[StringLength(50)]","Max length","'Name' max 50 chars"},
                    new(){"[MinLength(8)]","Min length","'Password' min 8 chars"},
                    new(){"[EmailAddress]","Valid email format","'Email' invalid format"},
                    new(){"[Range(1,100)]","Numeric range","'Age' must be 1-100"},
                    new(){"[RegularExpression]","Pattern match","Custom pattern error"},
                    new(){"[Compare(\"Password\")]","Match another field","Passwords must match"},
                    new(){"[Url]","Valid URL","'Website' must be valid URL"},
                    new(){"[Phone]","Phone number format","'Phone' invalid format"},
                }
            },
            new() { Type="note", NoteType="success",
                Content="Use OnValidSubmit instead of OnSubmit — it only fires when all validation rules pass. This prevents your submit handler from running with invalid data. EditContext.Validate() manually triggers validation on demand." },
        },
        Examples = new()
        {
            new() { Title="Complete Registration Form with Live Validation", Language="razor",
                Code = @"@* Model with Data Annotations *@
public class RegisterModel
{
    [Required(ErrorMessage = ""Full name is required"")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = ""Name must be 2-50 characters"")]
    public string Name { get; set; } = """";

    [Required(ErrorMessage = ""Email is required"")]
    [EmailAddress(ErrorMessage = ""Please enter a valid email address"")]
    public string Email { get; set; } = """";

    [Required(ErrorMessage = ""Password is required"")]
    [MinLength(8, ErrorMessage = ""Password must be at least 8 characters"")]
    public string Password { get; set; } = """";

    [Required(ErrorMessage = ""Please confirm your password"")]
    [Compare(nameof(Password), ErrorMessage = ""Passwords do not match"")]
    public string ConfirmPassword { get; set; } = """";

    [Required(ErrorMessage = ""Age is required"")]
    [Range(16, 100, ErrorMessage = ""Age must be between 16 and 100"")]
    public int Age { get; set; }

    [Required(ErrorMessage = ""Please select your level"")]
    public string Level { get; set; } = """";

    [Range(typeof(bool), ""true"", ""true"", ErrorMessage = ""You must accept the terms"")]
    public bool AcceptsTerms { get; set; }
}

@* Razor Component *@
@page ""/register""

<EditForm Model=""model"" OnValidSubmit=""HandleValidSubmit"" OnInvalidSubmit=""HandleInvalidSubmit"">
    <DataAnnotationsValidator />

    <div class=""auth-field"">
        <label>Full Name</label>
        <div class=""auth-input-wrap"">
            <i class=""fa fa-user""></i>
            <InputText @bind-Value=""model.Name"" class=""form-control"" placeholder=""Priya Kumar"" />
        </div>
        <ValidationMessage For=""() => model.Name"" class=""field-error"" />
    </div>

    <div class=""auth-field"">
        <label>Email Address</label>
        <div class=""auth-input-wrap"">
            <i class=""fa fa-envelope""></i>
            <InputText @bind-Value=""model.Email"" class=""form-control"" placeholder=""you@example.com"" />
        </div>
        <ValidationMessage For=""() => model.Email"" class=""field-error"" />
    </div>

    <div class=""auth-field"">
        <label>Experience Level</label>
        <InputSelect @bind-Value=""model.Level"" class=""form-select"">
            <option value="""">-- Select Level --</option>
            <option value=""beginner"">Beginner</option>
            <option value=""intermediate"">Intermediate</option>
            <option value=""advanced"">Advanced</option>
        </InputSelect>
        <ValidationMessage For=""() => model.Level"" class=""field-error"" />
    </div>

    <div class=""auth-field"">
        <label class=""auth-checkbox-label"">
            <InputCheckbox @bind-Value=""model.AcceptsTerms"" />
            <span>I accept the Terms of Service</span>
        </label>
        <ValidationMessage For=""() => model.AcceptsTerms"" class=""field-error"" />
    </div>

    @if (!string.IsNullOrEmpty(statusMessage))
    {
        <div class=""art-note @statusType"">@statusMessage</div>
    }

    <button type=""submit"" class=""btn ep-btn-primary w-100"" disabled=""@isSubmitting"">
        @if (isSubmitting) { <span>Registering...</span> }
        else { <span><i class=""fa fa-rocket me-2""></i>Create Account</span> }
    </button>
</EditForm>

@code {
    private RegisterModel model = new();
    private string statusMessage = """";
    private string statusType = ""info"";
    private bool isSubmitting = false;

    private async Task HandleValidSubmit()
    {
        isSubmitting = true;
        await Task.Delay(1000); // Simulate API call
        statusMessage = $""Welcome, {model.Name}! Account created successfully."";
        statusType = ""success"";
        isSubmitting = false;
    }

    private void HandleInvalidSubmit()
    {
        statusMessage = ""Please fix the errors above before submitting."";
        statusType = ""warning"";
    }
}",
                Output = "OnValidSubmit only fires when ALL validations pass.\nEach field shows its own error message inline.\nCompare attribute checks ConfirmPassword matches Password.\nRange(typeof(bool)) enforces checkbox must be checked.",
                Explanation = "EditForm tracks the model's validation state automatically. ValidationMessage For='() => model.Email' uses a lambda expression to bind to the specific property. OnValidSubmit vs OnInvalidSubmit gives you separate handlers for valid and invalid form submissions." }
        }
    };

    // ══════════════════════════════════════════════════════════════
    //  DSA TOPICS
    // ══════════════════════════════════════════════════════════════

    public static TutorialTopic DsaDynamicProgramming() => new()
    {
        Id = "dp", Title = "Dynamic Programming", CategoryId = "dsa",
        Difficulty = "Advanced", ReadMinutes = 22, Rating = 4.9, Views = 380000,
        PrevTopicId = "trees",
        Sections = new()
        {
            new() { Type="note", NoteType="info",
                Content="Dynamic Programming (DP) is an optimization technique that solves complex problems by breaking them into simpler overlapping subproblems and storing results to avoid recomputation. Apply DP when: (1) Optimal Substructure — optimal solution uses optimal sub-solutions. (2) Overlapping Subproblems — same subproblems solved repeatedly." },
            new() { Type="heading", Content="Top-Down vs Bottom-Up DP" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Approach","Method","Storage","Pros","Cons"} },
                TableRows = new(){
                    new(){"Top-Down","Recursion + Memoization","HashMap / array","Natural recursion, only solves needed subproblems","Call stack overhead"},
                    new(){"Bottom-Up","Iteration + Tabulation","DP array/table","No recursion, space-efficient","Must solve all subproblems"},
                }
            },
            new() { Type="heading", Content="DP Problem Patterns" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Pattern","Classic Problems","State Definition"} },
                TableRows = new(){
                    new(){"1D Linear DP","Fibonacci, Climbing Stairs, House Robber","dp[i] = f(dp[i-1], dp[i-2])"},
                    new(){"2D Grid DP","Unique Paths, Minimum Path Sum","dp[i][j] = f(dp[i-1][j], dp[i][j-1])"},
                    new(){"0/1 Knapsack","Subset Sum, Partition Equal Subset","dp[i][w] = max(skip, take item i)"},
                    new(){"Unbounded Knapsack","Coin Change, Rod Cutting","dp[amount] = min coins for amount"},
                    new(){"String DP","LCS, Edit Distance, Palindrome","dp[i][j] over two strings"},
                    new(){"Interval DP","Matrix Chain, Burst Balloons","dp[i][j] = optimal for range [i,j]"},
                    new(){"Tree DP","Diameter, Max Path Sum","dp on tree node children"},
                }
            },
            new() { Type="note", NoteType="warning",
                Content="DP Identification Checklist: Does the problem ask for min/max/count/exists? Can you make choices at each step? Do choices affect future options? Do subproblems repeat? If yes to all — it's DP!" },
        },
        Examples = new()
        {
            new() { Title="Fibonacci: Naive → Memo → Tabulation → Space-Optimized", Language="java",
                Code = @"public class FibonacciDP {

    // 1. NAIVE RECURSION — O(2^n) — NEVER use for large n!
    static long fibNaive(int n) {
        if (n <= 1) return n;
        return fibNaive(n-1) + fibNaive(n-2);
        // fib(50) = 20+ billion recursive calls!
    }

    // 2. TOP-DOWN: Memoization — O(n) time, O(n) space
    static Map<Integer, Long> memo = new HashMap<>();
    static long fibMemo(int n) {
        if (n <= 1) return n;
        if (memo.containsKey(n)) return memo.get(n); // Cache hit!
        long result = fibMemo(n-1) + fibMemo(n-2);
        memo.put(n, result); // Store result
        return result;
    }

    // 3. BOTTOM-UP: Tabulation — O(n) time, O(n) space
    static long fibTable(int n) {
        if (n <= 1) return n;
        long[] dp = new long[n+1];
        dp[0] = 0; dp[1] = 1;
        for (int i = 2; i <= n; i++) {
            dp[i] = dp[i-1] + dp[i-2]; // Build from base cases up
        }
        return dp[n];
    }

    // 4. SPACE OPTIMIZED — O(n) time, O(1) space
    static long fibOptimal(int n) {
        if (n <= 1) return n;
        long prev2 = 0, prev1 = 1;
        for (int i = 2; i <= n; i++) {
            long curr = prev1 + prev2;
            prev2 = prev1;
            prev1 = curr;
        }
        return prev1;
    }

    public static void main(String[] args) {
        System.out.println(fibNaive(10));    // 55 (fast for small n)
        System.out.println(fibMemo(80));     // 23416728348161
        System.out.println(fibTable(80));    // 23416728348161
        System.out.println(fibOptimal(100)); // 354224848179261915075
    }
}",
                Output = "55\n23416728348161\n23416728348161\n354224848179261915075",
                Explanation = "Naive: exponential — fib(40) takes seconds. Memo: cache eliminates recomputation — O(n) calls total. Table: fill array bottom-up, no recursion. Optimal: only store previous 2 values — O(1) space. Always use the last approach in interviews." },

            new() { Title="0/1 Knapsack + Coin Change DP", Language="java",
                Code = @"public class KnapsackDP {

    // 0/1 Knapsack — each item used at most once
    // dp[i][w] = max value with first i items, capacity w
    static int knapsack(int[] weights, int[] values, int W) {
        int n = weights.length;
        int[][] dp = new int[n+1][W+1];

        for (int i = 1; i <= n; i++) {
            for (int w = 0; w <= W; w++) {
                dp[i][w] = dp[i-1][w];  // Skip item i
                if (weights[i-1] <= w) {
                    int take = values[i-1] + dp[i-1][w - weights[i-1]];
                    dp[i][w] = Math.max(dp[i][w], take);  // Take item i
                }
            }
        }
        return dp[n][W];
    }

    // Coin Change — unbounded: each coin used unlimited times
    // dp[amount] = min coins needed for this amount
    static int coinChange(int[] coins, int amount) {
        int[] dp = new int[amount + 1];
        Arrays.fill(dp, amount + 1);  // Initialize with ""infinity""
        dp[0] = 0;  // Base case: 0 coins for amount 0

        for (int a = 1; a <= amount; a++) {
            for (int coin : coins) {
                if (coin <= a) {
                    dp[a] = Math.min(dp[a], dp[a - coin] + 1);
                }
            }
        }
        return dp[amount] > amount ? -1 : dp[amount];
    }

    public static void main(String[] args) {
        // Knapsack: items with (weight, value), capacity=8
        int[] w = {2, 3, 4, 5};
        int[] v = {3, 4, 5, 6};
        System.out.println(""Max value: "" + knapsack(w, v, 8)); // 10

        // Coin change: make 11 rupees with coins [1,5,6,9]
        int[] coins = {1, 5, 6, 9};
        System.out.println(""Min coins: "" + coinChange(coins, 11)); // 2 (5+6)
        System.out.println(""Min coins: "" + coinChange(coins, 15)); // 2 (6+9)

        // Impossible case
        System.out.println(coinChange(new int[]{2}, 3)); // -1
    }
}",
                Output = "Max value: 10\nMin coins: 2\nMin coins: 2\n-1",
                Explanation = "Knapsack: for each item decide to skip (dp[i-1][w]) or take (value[i] + dp[i-1][w-weight[i]]). Coin Change: for each amount, try all coins and take the minimum. Filling dp[amount]+1 as infinity makes Math.min logic clean. The 2D → 1D transformation saves memory." }
        }
    };

    // ══════════════════════════════════════════════════════════════
    //  PYTHON TOPICS
    // ══════════════════════════════════════════════════════════════

    public static TutorialTopic PythonDecorators() => new()
    {
        Id = "decorators", Title = "Decorators & Closures in Python", CategoryId = "python",
        Difficulty = "Advanced", ReadMinutes = 14, Rating = 4.8, Views = 225000,
        PrevTopicId = "control",
        Sections = new()
        {
            new() { Type="note", NoteType="info",
                Content="A decorator is a function that takes another function, wraps it with additional behavior, and returns the wrapped version. The @decorator syntax is sugar for: func = decorator(func). This requires Python's first-class functions — functions as objects." },
            new() { Type="heading", Content="How Decorators Work — Step by Step" },
            new() { Type="diagram",
                TableRows = new(){
                    new(){"Define decorator function"},
                    new(){"→"},
                    new(){"Define wrapper() inside — adds behavior before/after"},
                    new(){"→"},
                    new(){"Return wrapper function"},
                    new(){"→"},
                    new(){"@decorator syntax applies it: func = decorator(func)"},
                    new(){"→"},
                    new(){"*Calling func() now calls wrapper()"},
                }
            },
            new() { Type="heading", Content="Built-in Python Decorators" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Decorator","Use Case","Example"} },
                TableRows = new(){
                    new(){"@staticmethod","No self/cls needed","@staticmethod def validate(x):"},
                    new(){"@classmethod","Receives cls as first arg","@classmethod def from_dict(cls, d):"},
                    new(){"@property","Getter without calling","user.full_name  (not .full_name())"},
                    new(){"@property.setter","Setter with validation","@full_name.setter def full_name(self, v):"},
                    new(){"@functools.cache","Memoize results (3.9+)","@cache def fib(n): ..."},
                    new(){"@dataclass","Auto __init__/__repr__/__eq__","@dataclass class Point: x:float; y:float"},
                    new(){"@abstractmethod","Enforce override in child","@abstractmethod def area(self): ..."},
                }
            },
        },
        Examples = new()
        {
            new() { Title="Custom Decorators — Timer, Retry, Auth", Language="python",
                Code = @"import time
import functools
from typing import Callable, Any

# ── 1. Simple decorator ──────────────────────────────────────
def timer(func: Callable) -> Callable:
    @functools.wraps(func)  # Preserves func.__name__, __doc__
    def wrapper(*args, **kwargs):
        start  = time.perf_counter()
        result = func(*args, **kwargs)
        end    = time.perf_counter()
        print(f""{func.__name__} took {end - start:.4f}s"")
        return result
    return wrapper

# ── 2. Decorator factory (with arguments) ───────────────────
def retry(max_attempts: int = 3, delay: float = 1.0, exceptions=(Exception,)):
    def decorator(func: Callable) -> Callable:
        @functools.wraps(func)
        def wrapper(*args, **kwargs):
            for attempt in range(1, max_attempts + 1):
                try:
                    return func(*args, **kwargs)
                except exceptions as e:
                    print(f""Attempt {attempt}/{max_attempts} failed: {e}"")
                    if attempt < max_attempts:
                        time.sleep(delay)
            raise RuntimeError(f""{func.__name__} failed after {max_attempts} attempts"")
        return wrapper
    return decorator

# ── 3. Class-based decorator ─────────────────────────────────
class cache:
    """"""Memoization decorator — cache function results by arguments""""""
    def __init__(self, func: Callable):
        self.func  = func
        self._cache: dict = {}
        functools.update_wrapper(self, func)

    def __call__(self, *args):
        if args not in self._cache:
            self._cache[args] = self.func(*args)
        return self._cache[args]

    def clear(self):
        self._cache.clear()

# ── Usage ─────────────────────────────────────────────────────
@timer
def compute(n: int) -> int:
    return sum(i**2 for i in range(n))

@timer
@retry(max_attempts=3, delay=0.1, exceptions=(ConnectionError,))
def fetch_data(url: str) -> str:
    import random
    if random.random() < 0.5:
        raise ConnectionError(f""Network error fetching {url}"")
    return f""Data from {url}""

@cache
def fibonacci(n: int) -> int:
    if n <= 1: return n
    return fibonacci(n-1) + fibonacci(n-2)

# Test
result = compute(100_000)
print(f""Sum of squares: {result}"")

print(fibonacci(40))   # Fast — memoized!
print(fibonacci(40))   # Instant — cache hit

try:
    data = fetch_data(""https://api.example.com"")
    print(data)
except RuntimeError as e:
    print(e)",
                Output = "compute took 0.0234s\nSum of squares: 333328333350000\n102334155\n102334155\nAttempt 1/3 failed: Network error fetching https://api.example.com\nData from https://api.example.com",
                Explanation = "@functools.wraps is critical — without it, the wrapper function's __name__ would be 'wrapper' instead of the original. The cache class decorator stores results in a dict keyed by args tuple. Stacking decorators (@timer + @retry) applies bottom-up: retry wraps fetch_data, then timer wraps the retry wrapper." }
        }
    };

    // ══════════════════════════════════════════════════════════════
    //  ASP.NET TOPICS
    // ══════════════════════════════════════════════════════════════

    public static TutorialTopic AspNetDependencyInjection() => new()
    {
        Id = "di", Title = "Dependency Injection in ASP.NET Core", CategoryId = "aspnet",
        Difficulty = "Intermediate", ReadMinutes = 15, Rating = 4.9, Views = 210000,
        PrevTopicId = "middleware",
        Sections = new()
        {
            new() { Type="note", NoteType="info",
                Content="Dependency Injection (DI) is a design pattern where a class receives its dependencies from outside instead of creating them with 'new'. ASP.NET Core has DI built-in — register services in Program.cs, declare them in constructors, the framework provides them." },
            new() { Type="heading", Content="The DI Principle (D in SOLID)" },
            new() { Type="diagram",
                TableRows = new(){
                    new(){"WITHOUT DI: Controller creates its own dependencies (tightly coupled)"},
                    new(){"→"},
                    new(){"var repo = new SqlUserRepository(); // Hard to test! Hard to swap!"},
                    new(){"→"},
                    new(){"WITH DI: Controller declares dependencies, framework injects them"},
                    new(){"→"},
                    new(){"*Constructor(IUserRepository repo) // Easy to test! Easy to swap!"},
                }
            },
            new() { Type="heading", Content="Service Lifetimes" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Lifetime","Registration","Created","Destroyed","Use For"} },
                TableRows = new(){
                    new(){"Singleton","AddSingleton<>","Once at startup","App shuts down","Config, caches, thread-safe services"},
                    new(){"Scoped","AddScoped<>","Once per HTTP request","Request ends","DbContext, per-request state"},
                    new(){"Transient","AddTransient<>","Every injection","When scope/request ends","Lightweight stateless services"},
                }
            },
            new() { Type="note", NoteType="warning",
                Content="Captive Dependency: Never inject a Scoped service into a Singleton — the Scoped service outlives its intended lifetime! ASP.NET Core validates this at startup in Development mode and throws an InvalidOperationException." },
            new() { Type="heading", Content="Registering Services in Program.cs" },
            new() { Type="table",
                TableHeaders = new(){ new[]{"Method","Example","When To Use"} },
                TableRows = new(){
                    new(){"AddSingleton<I,C>","AddSingleton<IConfig, AppConfig>()","Thread-safe, expensive to create"},
                    new(){"AddScoped<I,C>","AddScoped<IUserRepo, EfUserRepo>()","Per-request (DbContext)"},
                    new(){"AddTransient<I,C>","AddTransient<IEmailSender, SmtpSender>()","Stateless operations"},
                    new(){"AddHttpClient<I,C>","AddHttpClient<IGitHub, GitHubClient>()","Typed HTTP clients with retry"},
                    new(){"AddDbContext<T>","AddDbContext<AppDbContext>(opts=>...)","EF Core database context"},
                }
            },
        },
        Examples = new()
        {
            new() { Title="DI Pattern — Interface, Registration, Injection", Language="csharp",
                Code = @"// ── Step 1: Define the interface ────────────────────────────
public interface ITutorialRepository
{
    Task<IEnumerable<Tutorial>> GetAllAsync();
    Task<Tutorial?> GetByIdAsync(string id);
    Task<IEnumerable<Tutorial>> GetByCategoryAsync(string categoryId);
    Task AddAsync(Tutorial tutorial);
    Task DeleteAsync(string id);
}

// ── Step 2: Implement it (real implementation) ───────────────
public class EfTutorialRepository : ITutorialRepository
{
    private readonly AppDbContext _db;
    private readonly ILogger<EfTutorialRepository> _logger;

    // Dependencies injected via constructor — DI handles it
    public EfTutorialRepository(AppDbContext db,
        ILogger<EfTutorialRepository> logger)
    {
        _db     = db;
        _logger = logger;
    }

    public async Task<IEnumerable<Tutorial>> GetAllAsync()
    {
        _logger.LogInformation(""Fetching all tutorials"");
        return await _db.Tutorials
            .OrderBy(t => t.Title)
            .ToListAsync();
    }

    public async Task<Tutorial?> GetByIdAsync(string id)
        => await _db.Tutorials.FindAsync(id);

    public async Task<IEnumerable<Tutorial>> GetByCategoryAsync(string categoryId)
        => await _db.Tutorials
                    .Where(t => t.CategoryId == categoryId)
                    .ToListAsync();

    public async Task AddAsync(Tutorial tutorial)
    {
        _db.Tutorials.Add(tutorial);
        await _db.SaveChangesAsync();
        _logger.LogInformation(""Added tutorial: {Id}"", tutorial.Id);
    }

    public async Task DeleteAsync(string id)
    {
        var t = await GetByIdAsync(id);
        if (t != null) { _db.Tutorials.Remove(t); await _db.SaveChangesAsync(); }
    }
}

// ── Step 3: Register in Program.cs ──────────────────────────
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString(""Default"")));

// Swap implementations by changing ONE line here:
builder.Services.AddScoped<ITutorialRepository, EfTutorialRepository>();
// builder.Services.AddScoped<ITutorialRepository, InMemoryTutorialRepository>(); // testing!

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// ── Step 4: Inject in Controller ────────────────────────────
[ApiController]
[Route(""api/[controller]"")]
public class TutorialsController : ControllerBase
{
    private readonly ITutorialRepository _repo;

    // Constructor injection — no 'new' keyword needed
    public TutorialsController(ITutorialRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _repo.GetAllAsync());

    [HttpGet(""{id}"")]
    public async Task<IActionResult> GetById(string id)
    {
        var tutorial = await _repo.GetByIdAsync(id);
        return tutorial is null ? NotFound() : Ok(tutorial);
    }

    [HttpGet(""category/{catId}"")]
    public async Task<IActionResult> GetByCategory(string catId)
        => Ok(await _repo.GetByCategoryAsync(catId));
}

// ── Step 5: Inject in Blazor Component ──────────────────────
// @inject ITutorialRepository TutorialRepo
// var tutorials = await TutorialRepo.GetByCategoryAsync(""java"");",
                Output = "GET /api/tutorials → 200 OK [{id:'intro',title:'Introduction',...}]\nGET /api/tutorials/java-intro → 200 OK {id:'java-intro',...}\nGET /api/tutorials/unknown → 404 Not Found\nGET /api/tutorials/category/java → 200 OK [all java tutorials]",
                Explanation = "Program.cs registers EfTutorialRepository as the implementation of ITutorialRepository. To switch to an in-memory implementation for testing, change ONE line. The controller never creates dependencies — DI resolves the entire graph automatically including DbContext and ILogger." }
        }
    };
}
