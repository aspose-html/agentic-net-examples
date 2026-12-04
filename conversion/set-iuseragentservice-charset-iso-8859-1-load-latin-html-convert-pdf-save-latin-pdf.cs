// Set IUserAgentService.CharSet to ISO-8859-1, load latin.html, convert to PDF, save latin.pdf.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "latin.html";
            string outputPath = "latin.pdf";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><meta charset=\"ISO-8859-1\"><title>Latin Sample</title></head><body><p>ÁáÉéÍíÓóÚúÑñÇç</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Create configuration and set charset via IUserAgentService
            var config = new Aspose.Html.Configuration();
            var userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.CharSet = "ISO-8859-1";

            // Load the HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(inputPath, config);

            // Prepare PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}