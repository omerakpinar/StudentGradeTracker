using System.Globalization;

namespace StudentGradeTracker;

internal class Program
{
    private static readonly List<Student> Students = new();

    private static void Main()
    {
        Console.Title = "Student Grade Tracker";

        while (true)
        {
            ShowMenu();
            Console.Write("Choose an option: ");
            string? choice = Console.ReadLine();

            Console.Clear();

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    ListStudents();
                    break;
                case "3":
                    SearchStudent();
                    break;
                case "4":
                    ShowClassAverage();
                    break;
                case "5":
                    DeleteStudent();
                    break;
                case "0":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }

            Pause();
        }
    }

    private static void ShowMenu()
    {
        Console.Clear();
        Console.WriteLine("============================");
        Console.WriteLine("   STUDENT GRADE TRACKER");
        Console.WriteLine("============================");
        Console.WriteLine("1 - Add student");
        Console.WriteLine("2 - List students");
        Console.WriteLine("3 - Search student");
        Console.WriteLine("4 - Show class average");
        Console.WriteLine("5 - Delete student");
        Console.WriteLine("0 - Exit");
        Console.WriteLine("============================");
    }

    private static void AddStudent()
    {
        Console.WriteLine("ADD STUDENT");
        Console.WriteLine("-----------");

        string name = ReadRequiredText("Student name: ");
        double midterm = ReadGrade("Midterm grade (0-100): ");
        double finalExam = ReadGrade("Final grade (0-100): ");

        Students.Add(new Student(name, midterm, finalExam));
        Console.WriteLine("\nStudent added successfully.");
    }

    private static void ListStudents()
    {
        Console.WriteLine("STUDENT LIST");
        Console.WriteLine("------------");

        if (Students.Count == 0)
        {
            Console.WriteLine("No students have been added yet.");
            return;
        }

        Console.WriteLine($"{"No",-4}{"Name",-25}{"Midterm",-12}{"Final",-12}{"Average",-12}{"Status"}");
        Console.WriteLine(new string('-', 75));

        for (int i = 0; i < Students.Count; i++)
        {
            Student student = Students[i];
            Console.WriteLine(
                $"{i + 1,-4}{student.Name,-25}{student.Midterm,-12:F2}{student.FinalExam,-12:F2}{student.Average,-12:F2}{student.Status}");
        }
    }

    private static void SearchStudent()
    {
        Console.WriteLine("SEARCH STUDENT");
        Console.WriteLine("--------------");

        if (Students.Count == 0)
        {
            Console.WriteLine("No students have been added yet.");
            return;
        }

        string searchText = ReadRequiredText("Enter student name: ");

        List<Student> results = Students
            .Where(student => student.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (results.Count == 0)
        {
            Console.WriteLine("No matching student found.");
            return;
        }

        foreach (Student student in results)
        {
            Console.WriteLine($"\nName    : {student.Name}");
            Console.WriteLine($"Midterm : {student.Midterm:F2}");
            Console.WriteLine($"Final   : {student.FinalExam:F2}");
            Console.WriteLine($"Average : {student.Average:F2}");
            Console.WriteLine($"Status  : {student.Status}");
        }
    }

    private static void ShowClassAverage()
    {
        Console.WriteLine("CLASS STATISTICS");
        Console.WriteLine("----------------");

        if (Students.Count == 0)
        {
            Console.WriteLine("No students have been added yet.");
            return;
        }

        double classAverage = Students.Average(student => student.Average);
        int passedCount = Students.Count(student => student.Average >= 50);
        int failedCount = Students.Count - passedCount;

        Console.WriteLine($"Number of students : {Students.Count}");
        Console.WriteLine($"Class average      : {classAverage:F2}");
        Console.WriteLine($"Passed             : {passedCount}");
        Console.WriteLine($"Failed             : {failedCount}");
    }

    private static void DeleteStudent()
    {
        Console.WriteLine("DELETE STUDENT");
        Console.WriteLine("--------------");

        if (Students.Count == 0)
        {
            Console.WriteLine("No students have been added yet.");
            return;
        }

        ListStudents();
        int number = ReadInteger("\nEnter student number to delete: ", 1, Students.Count);

        Student deletedStudent = Students[number - 1];
        Students.RemoveAt(number - 1);

        Console.WriteLine($"{deletedStudent.Name} was deleted successfully.");
    }

    private static string ReadRequiredText(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            Console.WriteLine("This field cannot be empty.");
        }
    }

    private static double ReadGrade(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine()?.Replace(',', '.');

            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double grade)
                && grade >= 0
                && grade <= 100)
            {
                return grade;
            }

            Console.WriteLine("Please enter a valid grade between 0 and 100.");
        }
    }

    private static int ReadInteger(string message, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out int value)
                && value >= minimum
                && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Please enter a number between {minimum} and {maximum}.");
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }
}

internal class Student
{
    public Student(string name, double midterm, double finalExam)
    {
        Name = name;
        Midterm = midterm;
        FinalExam = finalExam;
    }

    public string Name { get; }
    public double Midterm { get; }
    public double FinalExam { get; }

    public double Average => (Midterm * 0.40) + (FinalExam * 0.60);
    public string Status => Average >= 50 ? "Passed" : "Failed";
}
