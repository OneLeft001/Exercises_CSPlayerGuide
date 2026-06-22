// See https://aka.ms/new-console-template for more information

using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

int choiceLength = 0;
string choiceHead = "";
string choiceFletching = "";
string arrowKind = "";

do
{

    do
    {

        Console.WriteLine("Would you like Normal Arrows, or Custom Arrows?");
        arrowKind = Console.ReadLine();

        if (arrowKind == "Normal Arrows" || arrowKind == "Custom Arrows")
        {
            break;
        }

        Console.WriteLine("Not an option.");

    } while (true);

    if (arrowKind == "Normal Arrows")
    {



        do
        {
            Console.WriteLine("Enter length 60-100: ");
            choiceLength = Convert.ToInt32(Console.ReadLine());

            if (choiceLength < 60 || choiceLength > 100)
            {

                Console.WriteLine("Invalid length!");

            }
            else if (choiceLength >= 60 || choiceLength <= 100)
            {
                break;
            }

        } while (true);

        do
        {

            Console.WriteLine("Enter head type:\n-steel\n-wood\n-obsidian");
            choiceHead = Console.ReadLine();

            if (choiceHead == "steel" || choiceHead == "wood" || choiceHead == "obsidian")
            {
                break;
            }

            Console.WriteLine("Invalid head type!");


        } while (true);

        do
        {

            Console.WriteLine("Enter fletching:\n-plastic\n-feathers\n-turkeyfeathers\n-goosefeathers");
            choiceFletching = Console.ReadLine();

            if (choiceFletching == "plastic" || choiceFletching == "feathers" || choiceFletching == "turkeyfeathers" ||
                choiceFletching == "goosefeathers")
            {

                break;

            }

            Console.WriteLine("Invalid fletching!");

        } while (true);


        Arrow _arrow = new Arrow(choiceHead, choiceLength, choiceFletching);

        break;

    }
    else if (arrowKind == "Custom Arrows")
    {

        do
        {

            Console.WriteLine("Custom arrows:");
            Console.WriteLine("[1] The Elite Arrow\n[2] The Beginner Arrow\n[3] The Marksman Arrow");
            string customArrow = Console.ReadLine();

            if (customArrow == "1")
            {

                Arrow _arrow = new Arrow();
                _arrow.SetElite("1");
                
                break;
            }
            else if (customArrow == "2")
            {

                Arrow _arrow = new Arrow();
                _arrow.SetElite("2");
                break;
            }
            else if (customArrow == "3")
            {

                Arrow _arrow = new Arrow();
                _arrow.SetElite("3");
                break;
            }
            Console.WriteLine("Invalid arrow type!");

        } while (true);

        break;

    }

} while (true);


class Arrow
{
    private int _length = 0;
    private arrowheadType _arrowHead;
    private fletchingType _fletching;
    private float _totalCost = 0.0f;
    
    private static int _eliteLength = 0;
    private static arrowheadType _eliteArrowHead;
    private static fletchingType _eliteFletching;
    private static float _eliteTotalCost = 0.0f;

    public void SetElite(string arrowKind)
    {
        CreateEliteArrow(arrowKind);
    }

    public static void CreateEliteArrow(string arrowKind)
    {

        if (arrowKind == "1")
        {

            _eliteLength = 95;
            _eliteArrowHead = arrowheadType.steel;
            _eliteFletching = fletchingType.plastic;
            
            CalculateEliteCost();
            

        }
        else if (arrowKind == "2")
        {
         
            _eliteLength = 75;
            _eliteArrowHead = arrowheadType.wood;
            _eliteFletching = fletchingType.goosefeathers;
            
            CalculateEliteCost();
            
        }
        else if (arrowKind == "3")
        {
            _eliteLength = 65;
            _eliteArrowHead = arrowheadType.steel;
            _eliteFletching = fletchingType.plastic;
            
            CalculateEliteCost();
        }
        
        Console.WriteLine(_eliteLength + " | " + _eliteArrowHead + " | " + _eliteFletching);
        Console.WriteLine("Total cost: $" + _eliteTotalCost);
        

    }
    
    private static void CalculateEliteCost()
    {

        switch (_eliteArrowHead)
        {
            case arrowheadType.steel:
                _eliteTotalCost += 10;
                break;
            case arrowheadType.wood:
                _eliteTotalCost += 3;
                break;
            case arrowheadType.obsidian:
                _eliteTotalCost += 5;
                break;
        }

        switch (_eliteFletching)
        {
            
            case fletchingType.plastic:
                _eliteTotalCost += 10;
                break;
            case fletchingType.turkeyfeathers:
                _eliteTotalCost += 5;
                break;
            case fletchingType.goosefeathers:
                _eliteTotalCost += 3;
                break;
            case fletchingType.feathers:
                _eliteTotalCost += 5;
                break;
            
        }

        _eliteTotalCost += _eliteLength * 0.5f;

    }

    public Arrow(){}
    public Arrow(string head, int length, string fletching)
    {
        
        _length = length;
        ArrowHeadAndFletching(head, fletching);
        CalculateCost();
        
        Console.WriteLine(length + " | " + head + " | " + fletching);
        Console.WriteLine("Total cost: $" + _totalCost);
        
        
        
    }

    public int GetLength { get{ return _length;} set{ _length = value; } }

    public arrowheadType GetHead{get{ return _arrowHead;} set{ _arrowHead = value; } }
    public fletchingType GetFletching{get{ return _fletching;} set{ _fletching = value; } }
    

    private void ArrowHeadAndFletching(string head, string fletching)
    {

        _arrowHead = head switch
        {

            "steel" => arrowheadType.steel,
            "wood" => arrowheadType.wood,
            "obsidian" => arrowheadType.obsidian


        };

        _fletching = fletching switch
        {
            
            "feathers" => fletchingType.feathers,
            "plastic"  => fletchingType.plastic,
            "turkeyfeathers"  => fletchingType.turkeyfeathers,
            "goosefeathers"  => fletchingType.goosefeathers

        };

    }

    private void CalculateCost()
    {

        switch (_arrowHead)
        {
            case arrowheadType.steel:
                _totalCost += 10;
                break;
            case arrowheadType.wood:
                _totalCost += 3;
                break;
            case arrowheadType.obsidian:
                _totalCost += 5;
                break;
        }

        switch (_fletching)
        {
            
            case fletchingType.plastic:
                _totalCost += 10;
                break;
            case fletchingType.turkeyfeathers:
                _totalCost += 5;
                break;
            case fletchingType.goosefeathers:
                _totalCost += 3;
                break;
            case fletchingType.feathers:
                _totalCost += 5;
                break;
            
        }

        _totalCost += _length * 0.5f;

    }
    
    public float GetCost()
    {
        return _totalCost;
    }
    
    
    
    
    public enum arrowheadType {steel, wood, obsidian}
    public enum fletchingType {plastic, turkeyfeathers, feathers, goosefeathers}
    
}