// Provide a base URL to ConvertHTML to correctly resolve relative links and resources during PDF generation.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string html = "<html><body><h1>Hello, Aspose.HTML!</h1><img src='images/pic.png' /></body></html>";
            string baseUrl = "https://example.com/";
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            string outputPath = "output.pdf";

            Aspose.Html.Converters.Converter.ConvertHTML(html, baseUrl, options, outputPath);

            Console.WriteLine("PDF successfully generated at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}