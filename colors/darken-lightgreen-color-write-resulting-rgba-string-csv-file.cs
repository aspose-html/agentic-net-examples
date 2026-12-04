// Use WithLuminosity to darken a lightgreen Color and write the resulting RGBA string to a CSV file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a lightgreen color
            Aspose.Html.Drawing.Color lightGreen = Aspose.Html.Drawing.Color.FromString("lightgreen");

            // Darken the color by reducing its luminosity (e.g., 50% of original)
            Aspose.Html.Drawing.Color darkened = lightGreen.WithLuminosity(0.5f);

            // Get the RGBA representation
            string rgba = darkened.ToRgbaString();

            // Prepare CSV content
            string csvContent = "RGBA\r\n" + rgba + "\r\n";

            // Define output path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "color.csv");

            // Write to CSV file
            File.WriteAllText(outputPath, csvContent);

            Console.WriteLine("RGBA value written to CSV: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}