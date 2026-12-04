// Convert an SVG file to PDF using static Converter.ConvertSVG one-line call and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output PDF paths
            System.String sourcePath = "sample.svg";
            System.String outputPath = "output.pdf";

            // Create a minimal SVG file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.String svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"green\" stroke-width=\"4\" fill=\"yellow\" /></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            // Set PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert SVG to PDF
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to PDF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}