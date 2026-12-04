// Adjust the hue of a blue Color using WithHue and record new RGB hex strings in a CSV.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define output CSV file
            string outputPath = "colors.csv";

            // Create base blue color
            Aspose.Html.Drawing.Color baseColor = Aspose.Html.Drawing.Color.FromRgb(0f, 0f, 255f);

            using (var writer = new StreamWriter(outputPath))
            {
                // Write CSV header
                writer.WriteLine("Hue,Hex");

                // Adjust hue from 0 to 330 degrees in steps of 30
                for (int hue = 0; hue < 360; hue += 30)
                {
                    // Create a new color with the specified hue
                    Aspose.Html.Drawing.Color newColor = baseColor.WithHue(hue);

                    // Get the RGB hex representation
                    string hex = newColor.ToRgbHexString();

                    // Write to CSV
                    writer.WriteLine($"{hue},{hex}");
                }
            }

            Console.WriteLine($"CSV file created at: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}