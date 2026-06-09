namespace Student_Registration_System.Utilities;
using System;

public class loginSequence
{
    public static void login()
    {
        bool loggedIn = false;

        while (!loggedIn)
        {
            Console.Write("Enter Username: ");
            string username = Console.ReadLine();
            Console.Write("Enter Password: ");
            string password = Console.ReadLine();

            if (username == "admin" && password == "password")
            {
                loggedIn = true;
                Console.Write("\nSuccessfully logged in!\nWelcome!");
                Thread.Sleep(3000);
                Console.Clear();
            }
            else
            {
                Console.WriteLine("\nIncorrect username or password");
                Thread.Sleep(800);
                Console.Clear();
            }
        
            
        }
        
        

    }

}