// See https://aka.ms/new-console-template for more information

int [] firstArray = new int [5];
int[] secondArray = new int [5];

Console.WriteLine("Please enter a number int the array.");
for (int i = 0; i < firstArray.Length; i++)
{
    
    Console.WriteLine($"Array slot {i}: ");
    firstArray[i] = int.Parse(Console.ReadLine());
    
}

for (int i = 0; i < firstArray.Length; i++)
{
    
    secondArray[i] = firstArray[i];
    
}

Console.Clear();
Console.WriteLine("Copying array into a new array...");

for (int i = 0; i < firstArray.Length; i++)
{
    
    Console.WriteLine("Numbers in original array: " + firstArray[i]);
    
}

for (int i = 0; i < secondArray.Length; i++)
{
    
    Console.WriteLine("Numbers in copy array: " + secondArray[i]);
    
}
