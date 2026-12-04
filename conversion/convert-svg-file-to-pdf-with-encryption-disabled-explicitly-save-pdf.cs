// Convert an SVG file to PDF with Encryption disabled explicitly and save the PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            System.String sourcePath = "sample.svg";
            System.String outputPath = "output.pdf";

            if (!System.IO.File.Exists(sourcePath))
            {
                System.String svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"blue\"/></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            // Explicitly disable encryption
            options.Encryption = null;

            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            System.Console.WriteLine("SVG has been successfully converted to PDF.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}