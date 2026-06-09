namespace Student_Registration_System.Utilities;

public class PrintHelp
{
    public static void help()
    {
        Console.Clear();
        Console.WriteLine("0: help");
        Console.WriteLine("1: Student Terminal");
        Console.WriteLine("2: Courses Terminal");
        Console.WriteLine("3: Enrollment Terminal");
        
        Console.WriteLine("\nPress Return to continue...");
        while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }
    }

}