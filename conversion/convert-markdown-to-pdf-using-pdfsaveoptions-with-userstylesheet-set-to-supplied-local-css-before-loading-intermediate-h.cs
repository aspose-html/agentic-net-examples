// Convert a Markdown file to a PDF using PdfSaveOptions with IUserAgentService.UserStyleSheet set to supplied local CSS text before loading through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output PDF file paths
            string sourcePath = "sample.md";
            string savePath = "output.pdf";

            // Create a sample markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown content.");
            }

            // Create configuration and set a custom CSS style sheet
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.UserStyleSheet = "body { font-family: Arial; margin: 20px; }";

            // Convert Markdown to HTMLDocument using the configuration
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, config);

            // Prepare PDF save options (optional settings can be added here)
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert the HTMLDocument to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, savePath);

            Console.WriteLine($"Markdown file '{sourcePath}' has been successfully converted to PDF at '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}