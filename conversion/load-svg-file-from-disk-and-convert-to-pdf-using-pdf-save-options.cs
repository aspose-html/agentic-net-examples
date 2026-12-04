// Load an SVG file from disk and convert it to PDF using PdfSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.svg";
            string outputPath = "output.pdf";

            if (!System.IO.File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            System.Console.WriteLine("SVG has been successfully converted to PDF.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}