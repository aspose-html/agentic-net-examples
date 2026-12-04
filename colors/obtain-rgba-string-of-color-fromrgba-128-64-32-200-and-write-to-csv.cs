// Obtain the RGBA string of a Color created with FromRgba (128,64,32,200) and write it to a CSV file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a color using RGBA components
            Aspose.Html.Drawing.Color color = Aspose.Html.Drawing.Color.FromRgba(128f, 64f, 32f, 200f);
            // Get the RGBA string representation
            string rgbaString = color.ToRgbaString();

            // Prepare CSV content
            string csvContent = $"Rgba,{rgbaString}";

            // Write to a CSV file
            string outputPath = "color.csv";
            File.WriteAllText(outputPath, csvContent);

            Console.WriteLine($"RGBA string saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}