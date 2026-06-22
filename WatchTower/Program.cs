// See https://aka.ms/new-console-template for more information

Console.WriteLine("Enter X coordinate:");
int x = int.Parse(Console.ReadLine());
Console.WriteLine("Enter Y coordinate:");
int y = int.Parse(Console.ReadLine());

String theEnemy = "The enemy is to the ";

if (x < 0 && y > 0)
{
    
    Console.WriteLine(theEnemy + "Northwest!");
    
    
}
else if (x == 0 && y > 0)
{
    
    Console.WriteLine(theEnemy + "North!");
    
}
else if (x > 0 && y > 0)
{
    
    Console.WriteLine(theEnemy + "Northeast!");
    
}

if (x < 0 && y == 0)
{
    
    Console.WriteLine(theEnemy + "West!");
    
}
else if (x == 0 && y == 0)
{
    
    Console.WriteLine("The enemy is here!");
    
}
else if (x > 0 && y == 0)
{
    
    Console.WriteLine(theEnemy + "East!");
    
}

if (x < 0 && y < 0)
{
    
    Console.WriteLine(theEnemy + "Southwest!");
    
}
else if (x == 0 && y < 0)
{
    
    Console.WriteLine(theEnemy + "South!");
    
}
else if (x > 0 && y < 0)
{
    
    Console.WriteLine(theEnemy + "Southeast!");
    
}