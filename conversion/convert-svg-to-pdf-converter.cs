// Convert an SVG file to PDF using Converter.ConvertSVG with PdfSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            string sourcePath = "sample.svg";
            string outputPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            // Set PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to PDF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}