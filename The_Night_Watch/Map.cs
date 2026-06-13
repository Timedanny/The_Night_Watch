using System;

namespace The_Night_Watch
{
    public class Map
    {
        // Properties
        public int Width { get; private set; }
        public int Height { get; private set; }

        // constructor
        public Map(int width, int height)
        {
            Width = width;
            Height = height;
        }

        // Methods
        public void Draw(int playerX, int playerY, int potionX, int potionY, bool potionCollected)
        {
            Console.WriteLine("\n--- Courtyard Radar ---");
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (x == playerX && y == playerY)
                    {
                        Console.Write("P "); // Player's position
                    }
                    else if (x == potionX && y == potionY && potionCollected == false)
                    {
                        Console.Write("S "); // Stamina potion position
                    }
                    else
                    {
                        Console.Write(". "); // Empty space
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("------------------------");
        }
    }
}
