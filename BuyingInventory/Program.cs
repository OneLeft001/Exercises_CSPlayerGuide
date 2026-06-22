// See https://aka.ms/new-console-template for more information


float ropeCost = 10;
float torchesCost = 15;
float climbingEquipmentCost = 25;
float cleanWaterCost = 1;
float macheteCost = 20;
float canoeCost = 200;
float foodCost = 1;


Console.WriteLine("What is your name?");
string name = Console.ReadLine();


Console.WriteLine("The following items are available:");
Console.WriteLine("1 - Rope\n2 - Torches\n3 - Climbing Equipment\n4 - Clean Water\n5 - Machete\n6 - Canoe\n7 - Food Supplies");
Console.WriteLine("What number do you want to see the price of?");
int choice = Convert.ToInt32(Console.ReadLine());
string response;


if (name == "White")
{
    
    response = choice switch
    {
    
        1 => $"Rope cost {ropeCost / 2} gold",
        2 => $"Torches cost {torchesCost / 2} gold",
        3 => $"Climbing Equipment cost {climbingEquipmentCost / 2} gold",
        4 => $"Clean Water cost {cleanWaterCost / 2} gold",
        5 => $"Machete cost {macheteCost / 2} gold",
        6 => $"Canoe cost {canoeCost / 2} gold",
        7 => $"Food Supplies cost {foodCost / 2} gold",
        _ => "Not an option"
    
    };
    
}
else
{
    
    response = choice switch
    {
    
        1 => $"Rope cost {ropeCost} gold",
        2 => $"Torches cost {torchesCost} gold",
        3 => $"Climbing Equipment cost {climbingEquipmentCost} gold",
        4 => $"Clean Water cost {cleanWaterCost} gold",
        5 => $"Machete cost {macheteCost} gold",
        6 => $"Canoe cost {canoeCost} gold",
        7 => $"Food Supplies cost {foodCost} gold",
        _ => "Not an option"
    
    };
    
}



Console.WriteLine(response);