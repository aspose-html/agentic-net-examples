// Configure proxy settings to access websites behind corporate firewalls securely during conversion.

using System;
using System.Net;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Set default proxy for outbound HTTP requests (used by Aspose.Html internally)
            WebRequest.DefaultWebProxy = new WebProxy("http://proxyserver:8080");

            // Source URL to convert
            string url = "https://example.com";
            Aspose.Html.Url sourceUrl = new Aspose.Html.Url(url);

            // Output PDF file path
            string outputPath = "output.pdf";

            // PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertHTML(sourceUrl, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}