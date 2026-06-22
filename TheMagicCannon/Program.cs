// See https://aka.ms/new-console-template for more information

int loopTicks = 101;

for (int i = 1; i < loopTicks; i++)
{

    Console.Write(i + ": ");
    if (i % 3 == 0)
    {
        
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Fire");
        
    }else if (i % 5 == 0)
    {

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Electric");
        
    }else if (i % 3 == 0 && i % 5 == 0)
    {

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write("Fire, Electric");
        
    }
    else
    {
        
        Console.Write("Normal");
        
    }
    Console.WriteLine("");
    Console.ForegroundColor = ConsoleColor.Black;
    
}