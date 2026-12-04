// Convert an SVG file to PDF with PageSetup size set to Letter and save the PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.svg";
            string outputPath = "output.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(612, 792); // Letter size in points (8.5in x 11in)
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size);
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertSVG(inputPath, options, outputPath);

            System.Console.WriteLine("SVG has been successfully converted to PDF.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}