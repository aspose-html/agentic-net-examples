// Using supplied local HTML, create internal CSS using -aspose- functions for page count in header, render PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        string inputPath = "sample.html";
        string outputPath = "result.pdf";

        // Ensure sample HTML exists
        if (!File.Exists(inputPath))
        {
            File.WriteAllText(inputPath,
                "<!DOCTYPE html>" +
                "<html>" +
                "<head><title>Sample</title></head>" +
                "<body>" +
                "<h1>Hello World</h1>" +
                "<p>This is a sample page to demonstrate page count in header.</p>" +
                "</body>" +
                "</html>");
        }

        try
        {
            // Create configuration and inject internal CSS for page count
            Aspose.Html.Configuration config = Aspose.Html.Configuration.Create();
            Aspose.Html.Services.IUserAgentService userAgentService =
                (Aspose.Html.Services.IUserAgentService)config.GetService(typeof(Aspose.Html.Services.IUserAgentService));

            userAgentService.UserStyleSheet =
                "@page { @top-center { content: \"Page \" counter(page) \" of \" counter(pages); } }";

            // Load the HTML document with the custom configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config);

            // Set PDF save options (optional customizations can be added here)
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF generated successfully at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}