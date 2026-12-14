using System;
// To exceed requirements, I added an option to the menu that allows the user to display how many activities they have completed.
class Program
{
    static void Main(string[] args)
    {   
        Menu menu = new Menu();
        string userInput = "";
        int activitiesDone = 0;
        bool done;

        Console.Clear();
        
        while (userInput != "quit")
        {
            done = false;
            menu.DisplayMenu();
            userInput = Console.ReadLine();

            if (userInput == "1")
            {
                done = true;
                BreathingActivity breathActivity = new BreathingActivity();
                breathActivity.RunBreathActivity();
            }
            
            else if (userInput == "2")
            {
                done = true;
                ReflectingActivity reflectActivity = new ReflectingActivity();
                reflectActivity.RunReflectActivity();
            }

            else if (userInput == "3")
            {
                done = true;
                ListingActivity listActivity = new ListingActivity();
                listActivity.RunListActivity();
            }

            else if (userInput == "4")
            {
                if (activitiesDone == 1)
                {
                    Console.WriteLine($"\nYou've completed {activitiesDone} activity!");
                    Thread.Sleep(4000);
                    Console.Clear();  
                }

                else
                {
                    Console.WriteLine($"\nYou've completed {activitiesDone} activities!");
                    Thread.Sleep(4000);
                    Console.Clear();   
                }
            }

            else if (userInput == "5")
            {
                break;
            }

            else
            {
                Console.WriteLine("\nThat is not an option. Please choose again!");
                Thread.Sleep(4000);
                Console.Clear();
            }

            if (done)
            {
                activitiesDone++;
            }


        }
    }
}