// See https://aka.ms/new-console-template for more information

int Countdown(int number)
{
    Console.WriteLine("Current count: " + number);
    Console.Read();
    if(number == 1) return 1;
    return Countdown(number - 1);

}

Countdown(10);