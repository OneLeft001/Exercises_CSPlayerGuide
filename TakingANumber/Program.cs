// See https://aka.ms/new-console-template for more information

int AskForNumber(string text)
{
    
    Console.WriteLine(text);
    return int.Parse(Console.ReadLine());
    
}

int AskForNumberInRange(string text, int min, int max)
{
    
    Console.WriteLine(text);
    int answer = 0;
    do
    {
        
        answer = int.Parse(Console.ReadLine());

        if (answer < min || answer > max || answer == min && answer == min || answer == max)
        {
            Console.WriteLine("Out of range, try again:");
        }
        else
        {
            return answer;
        }

    } while (true);

}

int answer = 0;
answer = AskForNumber("What is the airspeed velocity of an unladen swallow?");
Console.WriteLine(answer);

answer = AskForNumberInRange("What is in between 1 and 3?", 1, 3);
Console.WriteLine(answer);