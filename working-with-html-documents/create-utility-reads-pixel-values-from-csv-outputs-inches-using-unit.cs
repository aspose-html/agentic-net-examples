// Create a utility that reads pixel values from a CSV and outputs corresponding inches using Unit.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string csvPath = "pixels.csv";

            // Create a sample CSV if it doesn't exist
            if (!File.Exists(csvPath))
            {
                // Each line can contain one or multiple pixel values separated by commas
                File.WriteAllText(csvPath, "96\n192\n288,384\n");
            }

            string[] lines = File.ReadAllLines(csvPath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(',');
                foreach (string part in parts)
                {
                    if (double.TryParse(part.Trim(), out double pixelCount))
                    {
                        double inches = Aspose.Html.Drawing.Unit.FromPixels(pixelCount)
                            .GetValue(Aspose.Html.Drawing.UnitType.In);
                        Console.WriteLine($"Pixel count: {pixelCount} => Inches: {inches:F4}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}