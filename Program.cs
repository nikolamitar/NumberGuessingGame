using System;

namespace NumberGuessingGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int number = random.Next(1, 101);
            int count = 0;
            bool playAgain = true;
            while (playAgain)
            {
                Console.WriteLine("Guess the random number between 1 and 100");
                if (!int.TryParse(Console.ReadLine(), out int guess))
                {
                    Console.WriteLine("Please enter a valid whole number.");
                    continue;
                }
                if (guess < 1 || guess > 100)
                {
                    Console.WriteLine("Please enter a number between 1 and 100.");
                    continue;
                }
                count++;
                if (guess > number)
                {
                    Console.WriteLine("Too high. Try again");
                }
                else if (guess < number)
                {
                    Console.WriteLine("Too low. Try again");
                }
                else
                {
                    Console.WriteLine($"Correct! The random number was {number}");
                    Console.WriteLine($"Number of attempts: {count}");
                    bool validChoice = false;

                    while (!validChoice)
                    {
                        Console.WriteLine("Do you want to play again? Type 1 for yes or 0 for no.");

                        if (!int.TryParse(Console.ReadLine(), out int choice))
                        {
                            Console.WriteLine("Please enter 1 or 0.");
                            continue;
                        }

                        if (choice == 0)
                        {
                            playAgain = false;
                            validChoice = true;
                        }
                        else if (choice == 1)
                        {
                            number = random.Next(1, 101);
                            count = 0;
                            validChoice = true;
                        }
                        else
                        {
                            Console.WriteLine("Please enter only 1 or 0.");
                        }
                    }


                }
            }        
        }
    }
}
