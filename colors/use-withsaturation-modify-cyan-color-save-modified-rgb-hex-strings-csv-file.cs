// Use WithSaturation to modify a cyan Color and save modified RGB hex strings to a CSV file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define the output CSV file path
            string csvPath = "ColorSaturation.csv";

            // Create the original cyan color using Aspose.Html.Drawing.Color
            Aspose.Html.Drawing.Color cyan = Aspose.Html.Drawing.Color.FromRgb(0f, 1f, 1f);

            // Modify the color's saturation (e.g., reduce to 50%)
            Aspose.Html.Drawing.Color modified = cyan.WithSaturation(0.5f);

            // Get hex representations
            string originalHex = cyan.ToRgbHexString();   // e.g., "#00FFFF"
            string modifiedHex = modified.ToRgbHexString();

            // Write results to CSV
            using (var writer = new StreamWriter(csvPath, false))
            {
                writer.WriteLine("Original,Modified");
                writer.WriteLine($"{originalHex},{modifiedHex}");
            }

            Console.WriteLine($"CSV file created at: {Path.GetFullPath(csvPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}