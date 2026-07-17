namespace TheColor
{

    public class Color
    {

        public static int[] white { get; set; } = [255, 255, 255];
        public static int[] black { get; set; } = [0, 0, 0];
        public static int[] red { get; set; } = [255, 0, 0];
        public static int[] orange { get; set; } = [255, 165, 0];
        public static int[] yellow { get; set; } = [255, 255, 0];
        public static int[] green { get; set; } = [0, 128, 0];
        public static int[] blue { get; set; } = [0, 0, 255];
        public static int[] purple { get; set; } = [128, 0, 128];
        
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