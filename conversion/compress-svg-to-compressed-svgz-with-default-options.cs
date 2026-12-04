// Compress the SVG by saving to compressed.svgz using default SVGZSaveOptions.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.svg";
            string outputPath = "compressed.svgz";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            // Load the SVG document
            var document = new Aspose.Html.Dom.Svg.SVGDocument(inputPath);

            // Use default SVGZ save options
            var options = new Aspose.Html.Dom.Svg.Saving.SVGZSaveOptions();

            // Save the compressed SVGZ file
            document.Save(outputPath, options);

            System.Console.WriteLine("SVG compressed and saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}