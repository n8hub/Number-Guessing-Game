using System;

class Program
{
    static void Main(string[] args)
    {
        int number = new Random().Next(1, 101);
        int attempts = 0;
        int gnumber = 0;
        Console.WriteLine("Welcome to the Number Guessing Game!");
        Console.WriteLine("Enter a number between 1 and 100:");
        while (gnumber != number)
        {
            gnumber = Convert.ToInt32(Console.ReadLine());
            attempts++;
            if (gnumber < number)
            {
                Console.WriteLine("Too low! Try again:");
            }
            else if (gnumber > number)
            { Console.WriteLine("Too high! Try again:"); }
            else
            {
                Console.WriteLine("Congratulations! You've guessed the number!");
                Console.WriteLine("The total attempts it took was " + attempts);
            }
        }


    }
}