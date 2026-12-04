// Convert an SVG file to PDF using default Converter options.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path and output PDF file path
            string sourcePath = "sample.svg";
            string outputPath = "sample.pdf";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"blue\"/></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            // Default PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}