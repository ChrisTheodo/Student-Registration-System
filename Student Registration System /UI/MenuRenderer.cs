namespace Student_Registration_System.UI;

public class MenuRenderer
{
    public static void DrawMenu(string[] options, int currentlyselected)
    {
        Console.Clear();
        Console.WriteLine("---- Main Terminal ----");

        for (int i = 0; i < options.Length; i++)
        {
            if (i == currentlyselected)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"> {options[i]}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($" {options[i]}");
            }
        }

        Console.ResetColor();
    }
}