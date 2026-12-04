// Convert an SVG file to PDF with PdfSaveOptions.PageSetup set to custom size 500x700 points and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputSvgPath = "sample.svg";
            string outputPdfPath = "output.pdf";

            if (!File.Exists(inputSvgPath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='blue'/></svg>";
                File.WriteAllText(inputSvgPath, svgContent);
            }

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(500, 700));

            Aspose.Html.Converters.Converter.ConvertSVG(inputSvgPath, options, outputPdfPath);

            Console.WriteLine("SVG converted to PDF successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}