// Instantiate a Color with byte RGB values (10,20,30) and save its RGB string representation in a CSV file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Instantiate a color with RGB values (10, 20, 30)
            var color = Aspose.Html.Drawing.Color.FromRgb(10f, 20f, 30f);
            // Get its RGB string representation (e.g., "rgb(10,20,30)")
            string rgbString = color.ToRgbString();
            // Prepare CSV content (single column)
            string csvContent = rgbString;
            // Define output CSV file path
            string outputPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "color.csv");
            // Write the CSV content to the file
            System.IO.File.WriteAllText(outputPath, csvContent);
            System.Console.WriteLine($"RGB string saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}