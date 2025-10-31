- Online Course Enrollment System -

A simple C# project that demonstrates OOP concepts such as inheritance, polymorphism, enums, lists, and indexers.

🧩 Description

This program manages different types of online courses.
Each course has a name, instructor, and level (Beginner, Intermediate, Advanced).

There are two types of courses:

* VideoCourse – includes duration in hours

* LiveSession – includes date and time (schedule)

Courses are stored in a catalog that allows filtering by level.

* Main Classes

Course (abstract): base class with common properties

VideoCourse: derived from Course, adds DurationHours

LiveSession: derived from Course, adds Schedule

CourseCatalog: stores all courses and provides an indexer

catalog[Level.Beginner]


returns all beginner-level courses.

* How to Run

Open the project in Visual Studio or any C# IDE.

In the Main() method, add courses like this:

var catalog = new CourseCatalog();

catalog.Add(new VideoCourse("C# Basics", "Ali", Level.Beginner, 5.0));
catalog.Add(new LiveSession("OOP Workshop", "Sara", Level.Intermediate, new DateTime(2025, 11, 10, 18, 0, 0)));

catalog.PrintByLevel(Level.Beginner);
catalog.PrintByLevel(Level.Intermediate);


Run the program with:

dotnet run

📄 Example Output
=== Beginner Courses ===
 - C# Basics by Ali (Video Course - 5 hours)

=== Intermediate Courses ===
 - OOP Workshop by Sara (Live Session - 11/10/2025 6:00 PM)

🧠 Concepts Used

Enum

OOP (Inheritance, Polymorphism)

List<T>

Indexer

Encapsulation
