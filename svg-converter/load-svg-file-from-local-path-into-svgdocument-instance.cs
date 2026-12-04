// Load an SVG file from a local path into an SVGDocument instance.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        string inputPath = "sample.svg";

        // Create a minimal SVG file if it does not exist
        if (!File.Exists(inputPath))
        {
            string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><circle cx=""50"" cy=""50"" r=""40"" stroke=""green"" stroke-width=""4"" fill=""yellow"" /></svg>";
            File.WriteAllText(inputPath, svgContent);
        }

        try
        {
            // Load the SVG file into an SVGDocument instance
            var svgDocument = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);
            Console.WriteLine("SVG document loaded successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading SVG document: {ex.Message}");
        }
    }
}