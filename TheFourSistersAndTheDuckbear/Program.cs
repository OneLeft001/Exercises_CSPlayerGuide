// See https://aka.ms/new-console-template for more information


Console.WriteLine("Enter number of eggs: ");
int eggs = int.Parse(Console.ReadLine());
int sisters = 4;

Console.WriteLine("Egg given per sister: " + eggs / sisters);
Console.WriteLine("Remainder" + eggs % sisters);