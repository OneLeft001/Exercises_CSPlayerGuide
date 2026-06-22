// See https://aka.ms/new-console-template for more information

using System.Diagnostics;

Chest chestState = Chest.Lock;
String answer;


while (true)
{

    CheckState(chestState);
    answer = Console.ReadLine();
    Options();

}


void Options()
{

    if (answer.Equals("Open") && chestState == Chest.Lock)
    {
        Console.WriteLine("You cannot open the chest. You must unlock it first.");
    }
    else if (answer.Equals("Close") && chestState == Chest.Lock)
    {
        Console.WriteLine("The chest is already closed.");
    }
    else if (answer.Equals("Lock") && chestState == Chest.Lock)
    {
        Console.WriteLine("The chest is already locked.");
    }
    else if (answer.Equals("Lock") && chestState == Chest.Close)
    {
        chestState = Chest.Lock;
    }
    else if (answer.Equals("Unlock") && chestState == Chest.Lock)
    {
        
        chestState = Chest.Unlock;
        

    }
    else if (answer.Equals("Open") && chestState == Chest.Unlock)
    {
        chestState = Chest.Open;
    }
    else if (answer.Equals("Unlock") && chestState == Chest.Unlock)
    {
        Console.WriteLine("The chest is already unlocked.");
    }
    else if (answer.Equals("Lock") && chestState == Chest.Unlock)
    {
        chestState = Chest.Lock;
    }

    else if (answer.Equals("Open") && chestState == Chest.Open)
    {
        Console.WriteLine("Chest is already opened.");
    }
    else if (answer.Equals("Unlock") && chestState == Chest.Open)
    {
        Console.WriteLine("Chest is already unlocked.");
    }
    else if (answer.Equals("Lock") && chestState == Chest.Open)
    {
        Console.WriteLine("Can't lock while opened.");
    }
    else if (answer.Equals("Close") && chestState == Chest.Open)
    {
        chestState = Chest.Close;
    }
    
}

void CheckState(Chest chest)
{
    
    switch (chest)
    {
        
        case Chest.Lock:
            Console.WriteLine("The chest is locked. What do you want to do?");
            break;
        case Chest.Unlock:
            Console.WriteLine("The chest is unlocked. What do you want to do?");
            break;
        case Chest.Open:
            Console.WriteLine("The chest is opened. What do you want to do?");
            break;
        case Chest.Close:
            Console.WriteLine("The chest is closed. What do you want to do?");
            break;
        default:
            break;
        
        
    }
    
}


enum Chest
{
    Lock,
    Unlock,
    Open,
    Close

};
