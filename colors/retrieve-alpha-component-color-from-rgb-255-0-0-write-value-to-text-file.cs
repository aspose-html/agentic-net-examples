// Retrieve the alpha component of a Color from RGB (255,0,0) and write the value to a text file.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            Color color = Color.FromArgb(255, 0, 0);
            int alpha = color.A;
            string outputPath = "alpha.txt";
            File.WriteAllText(outputPath, alpha.ToString());
            Console.WriteLine($"Alpha component saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}