
using System;

const int BOARD_SIZE = 10;

string[] usernames =
{
    "Cindy Nero", "Andres Trozado", "Alba Sura", "Aide Piña", "Elena Nito",
    "Elton Tito", "Lola Mento", "Marcia Ana", "Marisol Girasol", "Pere Gil"
};

int[] scores =
{
    9998, 8888, 7777, 6666, 5555, 4444, 3333, 666, 222, 111
};

bool running = true;

while (running)
{
    Console.WriteLine();
    Console.WriteLine("Welcome to Mauro's Score Board!");
    Console.WriteLine();

    // Display the Top 10.
    for (int i = 0; i < BOARD_SIZE; i++)
    {
        Console.WriteLine("{0, -16} {1, 4}", usernames[i], scores[i]);
    }

    Console.WriteLine();
    Console.Write("Enter [N] New Score or [X] Exit: ");
    string choice = Console.ReadLine() ?? "";

    if (choice == "X" || choice == "x")
    {
        running = false;
    }
    else if (choice == "N" || choice == "n")
    {
        // Get a username with 1 to 16 characters.
        string username = "";

        while (username.Length < 1 || username.Length > 16)
        {
            Console.Write("Username (1-16 characters): ");
            username = Console.ReadLine() ?? "";

            if (username.Length < 1 || username.Length > 16)
            {
                Console.WriteLine("Invalid username. Try again.");
            }
        }

        // Get a score from 0 to 9999.
        int newScore = -1;
        bool validScore = false;

        while (validScore == false)
        {
            Console.Write("Score (0-9999): ");
            string scoreInput = Console.ReadLine() ?? "";

            if (int.TryParse(scoreInput, out newScore) &&
                newScore >= 0 && newScore <= 9999)
            {
                validScore = true;
            }
            else
            {
                Console.WriteLine("Invalid score. Try again.");
            }
        }

        // Find the correct position for the new score.
        int position = 0;

        while (position < BOARD_SIZE && newScore <= scores[position])
        {
            position++;
        }

        // Check if the score qualifies for the Top 10.
        if (position == BOARD_SIZE)
        {
            Console.WriteLine("That score did not make the Top 10.");
        }
        else
        {
            // Shift lower scores down one position.
            for (int i = BOARD_SIZE - 1; i > position; i--)
            {
                usernames[i] = usernames[i - 1];
                scores[i] = scores[i - 1];
            }

            // Insert the new username and score.
            usernames[position] = username;
            scores[position] = newScore;

            Console.WriteLine("The score was added to the Top 10.");
        }

        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        Console.ReadLine();
    }
    else
    {
        Console.WriteLine("Invalid option. Enter N or X.");
        Console.WriteLine();
        Console.Write("Press Enter to continue...");
        Console.ReadLine();
    }
}

Console.WriteLine();
Console.WriteLine("Thank you for using Mauro's Score Board! Have a nice day!");
