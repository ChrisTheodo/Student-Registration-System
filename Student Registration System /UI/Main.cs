using Student_Registration_System.Utilities;

namespace Student_Registration_System.UI;
using System;

public class Program
{
    static void Main(string[] args)
    {
        loginSequence.login();
        
        bool exit = false;
        int choice;

        while (!exit)
        {
            Console.Clear();
            Console.Write("Please select an operation (press '0' for help): ");
            choice = Console.Read();
            
            switch (choice)
            {
                default: Console.WriteLine("\n\nInvalid choice"); Thread.Sleep(765); break;
                case 0: PrintHelp.help(); break;
                case 1: StudentUI.Show(); break;
            }
        }
        
    }
}