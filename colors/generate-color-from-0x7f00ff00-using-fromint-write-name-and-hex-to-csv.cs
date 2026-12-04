// Generate a Color from encoding 0x7F00FF00 using FromInt and write name and hex string to a CSV file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create color from ARGB integer (0x7F00FF00)
            Aspose.Html.Drawing.Color color = Aspose.Html.Drawing.Color.FromInt(0x7F00FF00);

            // Get color name (if any) and hex representation
            string name = color.ToName();
            string hex = color.ToRgbHexString();

            // Prepare CSV content
            string csvLine = $"{name},{hex}";
            string outputPath = "color.csv";

            // Write to CSV file
            File.WriteAllText(outputPath, csvLine);

            Console.WriteLine($"Color information saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}