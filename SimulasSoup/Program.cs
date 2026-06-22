// See https://aka.ms/new-console-template for more information



//var foodCombo = (foodType.soup, mainIngredient.mushrooms, seasoning.spicy);

Console.WriteLine("Would you like, soup, stew, or gumbo?");
var foodChoice = (foodType.soup, mainIngredient.mushrooms, seasoning.spicy);
var answerFood = Console.ReadLine();
//foodChoice.Item1 = Console.ReadLine();
Console.WriteLine("What main ingredient would you like, mushrooms, chicken, carrots, or potatoes?");
var answerIngredient = Console.ReadLine();
Console.WriteLine("What flavour of seasoning, spicy, salty, sweet?");
//foodChoice.Item3 = Console.ReadLine();
var answerSeasoning = Console.ReadLine();

//Console.WriteLine(foodChoice.Item1 + ", " + foodChoice.Item2 + ", " + foodChoice.Item3);

foodType food;
if (Enum.TryParse(answerFood, out food))
{

    switch (food)
    {

        case foodType.soup:
            break;
        case foodType.gumbo:
            break;
        case foodType.stew:
            break;

    }
}
//
mainIngredient ingredient;
if (Enum.TryParse(answerIngredient, out ingredient))
{

    switch (ingredient)
    {
        case mainIngredient.mushrooms:
            break;
        case mainIngredient.chicken:
            break;
        case mainIngredient.potatoes:
            break;
        case mainIngredient.carrots:
            break;
            
    }
    
}
//
seasoning season;
if (Enum.TryParse(answerSeasoning, out season))
{

    switch (season)
    {
        
        case seasoning.spicy:
            break;
        case seasoning.salty:
            break;
        case seasoning.sweet:
            break;
            
    }
    
}

foodChoice.Item1 = food;
foodChoice.Item2 = ingredient;
foodChoice.Item3 = season;

Console.WriteLine(foodChoice.Item1 + ", " + foodChoice.Item2 + ", " + foodChoice.Item3);




enum foodType{soup, stew, gumbo};
enum mainIngredient{mushrooms, chicken, carrots, potatoes};
enum seasoning{spicy, salty, sweet};

