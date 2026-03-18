using System.Text.RegularExpressions;

namespace InsuranceApp
{
    internal class Program
    {
        //global variables 
        public static decimal deviceCost = 0;
        public static string deviceName;
        
        static void Main(string[] args)
        {
            //local variables
            List<string> DEVICECATAGORY = new List<string> {"Laptop","DeskTop", "Other Devices"};
            List<string> QUESTIONS = new List<string> {"Enter Device name", "Enter Device Catagory", "Enter Device Cost" };
            //display app title screen
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(" _____                                            ___              \r\n|_   _|                                          / _ \\             \r\n  | | _ __  ___ _   _ _ __ __ _ _ __   ___ ___  / /_\\ \\_ __  _ __  \r\n  | || '_ \\/ __| | | | '__/ _` | '_ \\ / __/ _ \\ |  _  | '_ \\| '_ \\ \r\n _| || | | \\__ \\ |_| | | | (_| | | | | (_|  __/ | | | | |_) | |_) |\r\n \\___/_| |_|___/\\__,_|_|  \\__,_|_| |_|\\___\\___| \\_| |_/ .__/| .__/ \r\n                                                      | |   | |    \r\n                                                      |_|   |_|    ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("insert ai message here");
            Console.WriteLine("\n\n\nPress Enter to Continue");
            Console.ReadLine();
            Console.Clear();

            Console.WriteLine(QUESTIONS[0]);
            deviceName = Console.ReadLine();
            Console.WriteLine(QUESTIONS[1]);
            Console.WriteLine(QUESTIONS[2]);
            Console.ReadLine();

            //ask if they want to enter another device 
            char continueInput = 'y';
            while (continueInput == 'y')
            {
                Console.WriteLine(OneDevice());
                Console.WriteLine("Press Enter to Continue");
                Console.ReadLine();
                Console.Clear();

                continueInput = CheckContinueInput("\n\nWould you like to insure another device? (y/n)");
                Console.Clear();

            }
            







        }

        static string OneDevice()
        {













            return "Cooper Ray Burns is a Spoon";
        }
        static char CheckContinueInput(string question)
        {
            while (true)
            {
                string userInput;
                Console.WriteLine(question);
                userInput = Console.ReadLine();

                //check if userInput is not empty and is either 'y' or 'n'
                if (!string.IsNullOrEmpty(userInput) && Regex.IsMatch(userInput, "^[yYnN]$"))
                {
                    return userInput.ToLower()[0];
                }
                else
                {
                    Console.WriteLine("Error: Only 'y' or 'n' is accepted");
                }

            }
        }

























        static int CheckInt(string question, int min, int max)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine(question);
                    int userInput = Convert.ToInt32(Console.ReadLine());

                    //check if user input is between min and max value
                    if (userInput >= min && userInput <= max)
                    {
                        return userInput;
                    }
                    else
                    {
                        Console.WriteLine($"Please enter a number between {min} and {max}");
                    }

                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Error: You must a number between {min} and {max}");
                    Console.ForegroundColor = ConsoleColor.White;
                }

            }
        }

    }
}
