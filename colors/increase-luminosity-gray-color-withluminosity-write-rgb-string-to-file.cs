// Increase the luminosity of a gray Color using WithLuminosity and write resulting RGB string to a file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var gray = Aspose.Html.Drawing.Color.FromGray(0.5f);
            var brighter = gray.WithLuminosity(0.8f);
            string rgb = brighter.ToRgbString();
            string outputPath = "result.txt";
            System.IO.File.WriteAllText(outputPath, rgb);
            Console.WriteLine($"Result saved to {outputPath}: {rgb}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}