// Convert an HTML document located at a URL to XPS format using a single‑line Converter method.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourceUrl = "https://example.com";
            string outputPath = "output.xps";

            var document = new Aspose.Html.HTMLDocument(sourceUrl);
            var options = new Aspose.Html.Saving.XpsSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}