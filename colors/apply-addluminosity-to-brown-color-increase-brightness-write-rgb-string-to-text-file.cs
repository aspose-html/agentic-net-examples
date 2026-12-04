// Apply AddLuminosity to a brown Color to increase brightness and write the RGB string to a text file.

using System;
using System.IO;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Create a brown color
            Color brown = Color.FromRgb(165, 42, 42);
            // Increase its luminosity
            Color brighter = brown.AddLuminosity(0.2f);
            // Get the RGB string representation
            string rgbString = brighter.ToRgbString();
            // Write the RGB string to a text file
            string outputPath = "color.txt";
            File.WriteAllText(outputPath, rgbString);
            Console.WriteLine($"RGB value saved to '{outputPath}': {rgbString}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}