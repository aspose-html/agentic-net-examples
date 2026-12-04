// Adjust HorizontalResolution and VerticalResolution to 250 DPI, render balancedRes.html to BalancedRes.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "balancedRes.html";
            string outputPath = "BalancedRes.pdf";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.HorizontalResolution = 250;
                options.VerticalResolution = 250;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}