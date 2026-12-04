// Initialize an HTMLDocument with a configured Configuration and render it to PDF using Converter.ConvertHTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            string html = "<!DOCTYPE html><html><body><h1>Hello, PDF!</h1></body></html>";
            var doc = new Aspose.Html.HTMLDocument(html, config);

            var options = new Aspose.Html.Saving.PdfSaveOptions();

            string outputPath = "output.pdf";

            Aspose.Html.Converters.Converter.ConvertHTML(doc, options, outputPath);

            Console.WriteLine("PDF conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}