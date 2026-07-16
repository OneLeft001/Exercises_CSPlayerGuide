namespace TheColor
{

    public class Color
    {
        
        
        
        private int[] colorValues;

        public Color()
        {

            colorValues = new int[3];
            colorValues[0] = 0;
            colorValues[1] = 0;
            colorValues[2] = 0;

        }

        public Color(int red, int green, int blue)
        {

            colorValues = new int[3];
            colorValues[0] = red;
            colorValues[1] = green;
            colorValues[2] = blue;

        }

        public void DisplayColor()
        {
            
            Console.WriteLine("Red: " + colorValues[0] + " Green: " + colorValues[1] + " Blue: " + colorValues[2]);
            
        }

    }
}