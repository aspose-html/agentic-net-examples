// Render three SVG files into a single PDF with custom page dimensions using SvgRenderer and PdfDevice.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input folder containing SVG files and output PDF path
            string inputFolder = "InputSvgs";
            string outputPath = "merged.pdf";

            // Ensure the input folder exists
            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);

            // Define SVG file paths
            string[] svgFiles = new string[]
            {
                Path.Combine(inputFolder, "svg1.svg"),
                Path.Combine(inputFolder, "svg2.svg"),
                Path.Combine(inputFolder, "svg3.svg")
            };

            // Minimal SVG contents (created if files are missing)
            string[] svgContents = new string[]
            {
                "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>",
                "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='green'/></svg>",
                "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><polygon points='100,10 40,180 190,60 10,60 160,180' fill='blue'/></svg>"
            };

            // Create sample SVG files if they do not exist
            for (int i = 0; i < svgFiles.Length; i++)
            {
                if (!File.Exists(svgFiles[i]))
                    File.WriteAllText(svgFiles[i], svgContents[i]);
            }

            // Set up PDF rendering options with custom page dimensions
            var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));

            // Create PDF device
            var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Create SVG renderer
            var renderer = new Aspose.Html.Rendering.SvgRenderer();

            // Render each SVG into the PDF (each call adds a new page)
            foreach (var svgPath in svgFiles)
            {
                var document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
                renderer.Render(device, document);
            }

            Console.WriteLine("Merged PDF created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}