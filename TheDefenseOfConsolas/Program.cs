// See https://aka.ms/new-console-template for more information

Console.Title = "Defense of Consolas";

Console.WriteLine("Target Row? ");
int targetRow = int.Parse(Console.ReadLine());
Console.WriteLine("Target Column? ");
int targetColumn = int.Parse(Console.ReadLine());
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("Deploy to:");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("(" + targetRow +  ", " + (targetColumn - 1) + ")");
Console.WriteLine("(" + (targetRow - 1) +  ", " + targetColumn + ")");
Console.WriteLine("(" + targetRow +  ", " + (targetColumn + 1) + ")");
Console.WriteLine("(" + (targetRow + 1) +  ", " + targetColumn + ")");

System.Console.Beep(440, 3000);
//Console.Beep(440, 1000);