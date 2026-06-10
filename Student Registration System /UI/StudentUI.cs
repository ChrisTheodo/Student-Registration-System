namespace Student_Registration_System.UI;

public class StudentUI
{
    public static void StudentTerminal()
    {
        int choice = 0;
        string[] options = {"Add A Student", "Display ALl Students", "Search Student By ID", "Delete Student", "Exit"};
        
        while (true)    //na to kano method gia na mhn to kano copy paste kai sta alla
        {
            MenuRenderer.DrawMenu(options, choice);
            var key = Console.ReadKey().Key;

            if (key == ConsoleKey.UpArrow)
            {
                if (choice == 0) choice = options.Length-1;
                else choice--;
            }
            else if (key == ConsoleKey.DownArrow)
            {
                if (choice == options.Length-1)  choice = 0;
                else choice++;
            }
            else if (key == ConsoleKey.Enter || key == ConsoleKey.Spacebar ||  key == ConsoleKey.RightArrow)
            {
                
            }
        }
        
        
        
    }
}