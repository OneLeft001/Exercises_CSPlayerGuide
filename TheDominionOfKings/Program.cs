// See https://aka.ms/new-console-template for more information

int estatePoint = 1;
int duchyPoint = 3;
int provincePoint = 6;

int estatesOwned;
int duchiesOwned;
int provincesOwned;

int sum;

Console.WriteLine("Enter number of estates: ");
estatesOwned = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter number of duchies: ");
duchiesOwned = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter number of provinces: ");
provincesOwned = Convert.ToInt32(Console.ReadLine());

sum = (estatesOwned * estatePoint) + (duchiesOwned * duchyPoint) + (provincesOwned * provincePoint);

Console.WriteLine($"Sum of Kingdom is {sum}");