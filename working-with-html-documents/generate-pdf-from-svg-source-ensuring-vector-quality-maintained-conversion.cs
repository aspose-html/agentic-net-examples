// Generate a PDF from an SVG source, ensuring vector quality is maintained during conversion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define SVG content
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"lightblue\"/><circle cx=\"100\" cy=\"100\" r=\"80\" fill=\"orange\"/></svg>";

            // Paths for input SVG and output PDF
            string sourcePath = "sample.svg";
            string outputPath = "output.pdf";

            // Write SVG content to a file
            System.IO.File.WriteAllText(sourcePath, svgContent);

            // Create PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert SVG to PDF while preserving vector quality
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("SVG successfully converted to PDF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}