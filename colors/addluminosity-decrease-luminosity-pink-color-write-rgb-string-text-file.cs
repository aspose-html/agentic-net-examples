// Use AddLuminosity to decrease luminosity of a pink Color and write the RGB string to a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define output file path
            string outputPath = "output.txt";

            // Original pink color (System.Drawing)
            System.Drawing.Color pink = System.Drawing.Color.Pink;

            // Convert to Aspose.Html.Drawing.Color (values are normalized to 0-1)
            Aspose.Html.Drawing.Color aspColor = Aspose.Html.Drawing.Color.FromRgb(
                pink.R / 255f,
                pink.G / 255f,
                pink.B / 255f);

            // Decrease luminosity (negative delta)
            Aspose.Html.Drawing.Color darker = aspColor.AddLuminosity(-0.2f);

            // Get RGB string representation
            string rgbString = darker.ToRgbString();

            // Write the result to a text file
            File.WriteAllText(outputPath, rgbString);

            Console.WriteLine($"RGB string written to '{outputPath}': {rgbString}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}