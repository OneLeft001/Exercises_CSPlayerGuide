// See https://aka.ms/new-console-template for more information

int correctAnswer = 0;
int guess = 0;

Console.WriteLine("User 1, enter a number between 0 and 100: ");

while (true)
{
    
    correctAnswer = int.Parse(Console.ReadLine());

    if (correctAnswer < 0 || correctAnswer > 100)
    {
        
        Console.WriteLine("Out of range. Try again: ");
        
    }
    else
    {
        break;
    }
    
}

Console.Clear();

Console.WriteLine("User 2, guess your number.");

while (true)
{
    
    Console.WriteLine("What is your next guess?");
    guess = int.Parse(Console.ReadLine());

    if (guess > correctAnswer)
    {
        
        Console.WriteLine(guess + " is too high.");
        
    }else if (guess < correctAnswer)
    {
        
        Console.WriteLine(guess + " is too low.");
        
    }
    else if (guess == correctAnswer)
    {
        
        Console.WriteLine("You guessed the number!");
        break;

    }
    
    
}