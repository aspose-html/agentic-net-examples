// Retrieve the name of a Color generated from FromRgb(255,165,0) using ToName and write it to a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a color from RGB values
            Aspose.Html.Drawing.Color color = Aspose.Html.Drawing.Color.FromRgb(255f, 165f, 0f);
            // Get the CSS color name
            string colorName = color.ToName();

            // Define output file path
            string outputPath = "color.txt";

            // Write the color name to the file
            File.WriteAllText(outputPath, colorName);

            Console.WriteLine($"Color name '{colorName}' has been written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}