int user1Number, user2Guess;

Console.Write("User 1, enter a number between 0 and 100: ");
user1Number = Convert.ToInt32(Console.ReadLine());
Console.Clear();
Console.WriteLine("User 2, guess the number.");

do
{
    Console.Write("What is your next guess? ");
    user2Guess = Convert.ToInt32(Console.ReadLine());

    if (user2Guess > user1Number)
    {
        Console.WriteLine($"{user2Guess} is too high.");
    }
    else if (user2Guess < user1Number)
    {
        Console.WriteLine($"{user2Guess} is too low.");
    }
    else
    {
        Console.WriteLine("You guessed the number!");
    }
}
while (user2Guess != user1Number);


