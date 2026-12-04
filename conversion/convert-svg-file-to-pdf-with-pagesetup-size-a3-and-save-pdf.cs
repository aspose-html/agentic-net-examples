// Convert an SVG file to PDF with PageSetup size set to A3 and save the PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputSvg = "sample.svg";
            string outputPdf = "output.pdf";

            if (!System.IO.File.Exists(inputSvg))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(inputSvg, svgContent);
            }

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(842, 1191));
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertSVG(inputSvg, options, outputPdf);

            Console.WriteLine("SVG converted to PDF successfully: " + outputPdf);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}