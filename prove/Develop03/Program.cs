using System;
// To exceed expectations I created a list of scripture objects for the program to choose from randomly when it runs.
class Program
{
    static void Main(string[] args)
    {
        string userInput = "";
        Random rnd = new Random();
        List<Scripture> scriptList =
        [
            new Scripture(new Reference("John", 3, 16), 
            "For God so loved the world that he gave his only begotten Son, that whosoever believeth in him should not perish, but have everlasting life."
            ),
            new Scripture(new Reference("Proverbs", 3, 5, 6), 
            "Trust in the LORD with all thine heart; and lean not unto thine own understanding. In all thy ways acknowledge him, and he shall direct thy paths."
            ),

            new Scripture(new Reference("Alma", 7, 11), 
            "And he shall go forth, suffering pains and afflictions and temptations of every kind; and this that the word might be fulfilled which saith he will take upon him the pains and the sicknesses of his people."
            ),

            new Scripture(new Reference("Moroni", 10, 4), 
            "And when ye shall receive these things, I would exhort you that ye would ask God, the Eternal Father, in the name of Christ, if these things are not true; and if ye shall ask with a sincere heart, with real intent, having faith in Christ, he will manifest the truth of it unto you, by the power of the Holy Ghost."
            )
        ];

        int rndScripture = rnd.Next(scriptList.Count());
        for (int i = 0; i < 4; i++)
        {
            Scripture scripture = scriptList[rndScripture];

            Console.Clear();
            Console.WriteLine($"{scripture.GetText()} \n");

            while (userInput != "quit")
            {
                if (scripture.IsFullyHidden())
                {
                    Console.Clear();
                    break;
                }
                
                else
                {
                    Console.WriteLine("Press enter to continue or type 'quit' to finish: ");
                    userInput = Console.ReadLine();

                    Console.Clear();
                    scripture.HideWords(3);
                    Console.WriteLine($"{scripture.GetText()} \n");
                }
            }            
        }
    }
}