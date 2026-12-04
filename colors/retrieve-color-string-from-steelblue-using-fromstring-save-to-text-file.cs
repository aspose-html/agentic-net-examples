// Retrieve color string of a Color parsed from "steelblue" using FromString and save it to a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Parse the color from the string "steelblue"
            Aspose.Html.Drawing.Color color = Aspose.Html.Drawing.Color.FromString("steelblue");
            
            // Retrieve the color name as a string
            string colorString = color.ToName();
            
            // Define output file path
            string outputPath = "color.txt";
            
            // Save the color string to the text file
            File.WriteAllText(outputPath, colorString);
            
            Console.WriteLine($"Color string saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}