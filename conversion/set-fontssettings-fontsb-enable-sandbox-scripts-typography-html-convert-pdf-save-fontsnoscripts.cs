// Set FontsSettings folder fontsB and enable sandbox Scripts, load typography.html, convert to PDF, save fontsNoScripts.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure input HTML file exists
            string inputPath = "typography.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Sample content.</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Create configuration and enable script sandbox
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            // Set custom fonts lookup folder
            Aspose.Html.Services.IUserAgentService service = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            service.FontsSettings.SetFontsLookupFolder("fontsB");

            // Load HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, configuration);

            // Convert to PDF
            string outputPath = "fontsNoScripts.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, new Aspose.Html.Saving.PdfSaveOptions(), outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}