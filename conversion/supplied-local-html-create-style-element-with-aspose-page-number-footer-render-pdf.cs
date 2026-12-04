// Using supplied local HTML, create a style element with -aspose- functions for page numbers in footer, render PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output PDF file paths
            string inputHtmlPath = "sample.html";
            string outputPdfPath = "output.pdf";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample Document</title>
</head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
    <p>This is a sample page to demonstrate page numbers in the footer.</p>
</body>
</html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Read HTML content
            string htmlContent = File.ReadAllText(inputHtmlPath);

            // Create configuration and set a user style sheet with -aspose- page number functions
            var configuration = Aspose.Html.Configuration.Create();
            var userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.UserStyleSheet = @"
@page {
    @bottom-center {
        content: ""Page "" counter(-aspose-page-number) "" of "" counter(-aspose-total-pages);
        font-size: 12pt;
        color: #555555;
    }
}";

            // Load HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument(htmlContent, configuration);

            // Set PDF save options (default options are sufficient for this example)
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            Console.WriteLine($"PDF successfully created at: {Path.GetFullPath(outputPdfPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}