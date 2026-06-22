// See https://aka.ms/new-console-template for more information

/* Program that want's user to describes a topic */
Console.WriteLine("What kind of thing are we talking about?");
String a = Console.ReadLine(); // Store topic
Console.WriteLine("How would you describe it? Big? Azure? Tattered?");
String b = Console.ReadLine(); // Store description of topic
String c = " of Doom"; // Segment of sentence
String d = "3000"; // Version of the Namer
Console.WriteLine("The " + b + " " + a + c + " " + d + "!");
