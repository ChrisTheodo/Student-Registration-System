namespace Student_Registration_System.UI;

public class MainUI
{
    public static void MainTerminal()
    {
        bool exit = false;
        int choice =0;
        string[] options = {"Students", "Courses", "Enrollment", "Exit"};

        while (!exit)    //na to kano method gia na mhn to kano copy paste kai sta alla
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
                switch (choice)
                {
                    case 0: StudentUI.StudentTerminal(); break;
                    case 1: break; // +++
                    case 2: break; // +++
                    case 3: exit = true; Console.Clear(); break;
                }
            }
        }

    }
}