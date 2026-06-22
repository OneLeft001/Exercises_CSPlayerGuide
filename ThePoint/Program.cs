// See https://aka.ms/new-console-template for more information


// The Point
/*
 
 - Origin Constructor (0,0)
 - X,Y Constructor
 - Main Method
 
 */

Point classA = new Point();
Point classB = new Point(2, 3);
Point classC = new Point(-4, 0);

Console.WriteLine("Class A: " + classA.X + ", " + classA.Y);
Console.WriteLine("Class B: " + classB.X + ", " + classB.Y);
Console.WriteLine("Class C: " + classC.X + ", " + classC.Y);



public class Point
{

    public int X { get; set; }
    public int Y { get; set; }
    
    public Point()
    {
        
        X = 0;
        Y = 0;
        
    }

    public Point(int x, int y)
    {
        
        X  = x;
        Y = y;
        
    }
 
 
}