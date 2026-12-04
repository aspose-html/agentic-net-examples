// Using supplied local HTML, create internal CSS using -aspose- functions to display page numbers in footer, render PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML and output PDF paths
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // CSS to add page numbers in the footer
            string footerCss = "@page { @bottom-center { content: \"Page \" counter(page) \" of \" counter(pages); } }";

            // Create Aspose.HTML configuration
            Aspose.Html.Configuration configuration = Aspose.Html.Configuration.Create();

            // Obtain the user agent service and set the internal stylesheet
            Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.UserStyleSheet = footerCss;

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, configuration);

            // Set PDF save options (default options are sufficient for this example)
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF successfully created at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}