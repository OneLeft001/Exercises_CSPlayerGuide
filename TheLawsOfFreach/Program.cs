// See https://aka.ms/new-console-template for more information


int[] array = new int [] {4, 51, -7, 13, -99, 15, -8, 45, 90};

int currentSmallest = int.MaxValue;

/*
for (int index = 0; index < array.Length; index++)
{
    
    if(array[index] < currentSmallest)
        currentSmallest = array[index];
    
}
Console.WriteLine(currentSmallest);

int total = 0;

for (int index = 0; index < array.Length; index++)
{
    
    total += array[index];
    
}
float average = (float)total / array.Length;
Console.WriteLine(average); */

foreach (int number in array)
{

    if (number == int.MinValue)
    {
        currentSmallest = number;
    }else if (number < currentSmallest)
    {
        currentSmallest = number;
    }
    
}
Console.WriteLine(currentSmallest);

int total = 0;
foreach (int number in array)
{
    
    total += number;
    
}
float average = total / array.Length;
Console.WriteLine(average);