// Create a black Color using the parameterless constructor and write its RGBA hex string to a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a black color using the parameterless constructor
            var color = new Aspose.Html.Drawing.Color();

            // Get the RGBA hex string representation
            string rgbaHex = color.ToRgbaHexString();

            // Write the hex string to a text file
            string outputFile = "color.txt";
            File.WriteAllText(outputFile, rgbaHex);

            Console.WriteLine($"RGBA hex string written to '{outputFile}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}