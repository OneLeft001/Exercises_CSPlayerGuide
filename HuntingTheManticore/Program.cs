// See https://aka.ms/new-console-template for more information

int distance = 0;
int cityHealth = 15;
int manticoreHealth = 10;
int cannonRange = 0;
int dealDamage = 0;

Console.ForegroundColor = ConsoleColor.Blue;
Console.WriteLine("Player 1, how far away from the city do you want to station the Manticore?");
distance = Int32.Parse(Console.ReadLine());
Console.ForegroundColor = ConsoleColor.Black;

while (true)
{
    

    if (distance > 100 || distance < 0)
    {
        Console.WriteLine("Out of range.");
        Console.WriteLine("Player 1, how far away from the city do you want to station the Manticore?");
        distance = Int32.Parse(Console.ReadLine());
    }
    else
    {
        break;
    }
    
}

Console.Clear();
Console.WriteLine("Player 2, it is your turn.");

int round = 1;
do
{

    dealDamage = CannanExpectedDamage(round);
    RoundDisplay();
    Shoot();

    if (cityHealth <= 0)
    {
        
        RoundDisplay();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("The Manticore has reached the city, the city has been destroyed!");
        
        break;
        
    }else if (manticoreHealth <= 0)
    {
        
        RoundDisplay();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("The Manticore has been destroyed! The city of Consolas has been saved!");
        

        break;

    }
    
    
    
    round++;
}while(true);


void RoundDisplay()
{
    
    Console.WriteLine("------------------------------------------");
    Console.WriteLine($"STATUS: Round: {round} City {cityHealth}/15 Manticore {manticoreHealth}/10");
    // Cannon expectation logic here
    Console.WriteLine($"The cannon is expected to deal {dealDamage} damage this round.");
    
    
}

int CannanExpectedDamage(int round)
{

    if (round % 3 == 0 && round % 5 == 0)
    {

        return 10;

    }
    else if (round % 3 == 0 || round % 5 == 0)
    {
        
        return 3;
        
    }
    else
    {
        
        return 1;
        
    }
    
}

void Shoot()
{
    
    Console.WriteLine("Enter the desired cannon range: ");
    Console.ForegroundColor = ConsoleColor.Yellow;
    int cannonRange = Int32.Parse(Console.ReadLine());
    Console.ForegroundColor = ConsoleColor.Black;

    if (cannonRange > distance)
    {
        
        Console.WriteLine("That round OVERSHOT the target.");
        cityHealth--;

    }
    else if (cannonRange < distance)
    {
        
        Console.WriteLine("That round FELL SHORT of the target.");
        cityHealth--;

    }
    else if (cannonRange == distance)
    {
        
        Console.WriteLine("That round was a DIRECT HIT!");
        manticoreHealth = manticoreHealth - dealDamage;
        
    }
    
}