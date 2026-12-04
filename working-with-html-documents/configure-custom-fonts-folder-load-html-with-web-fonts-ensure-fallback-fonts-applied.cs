// Configure custom fonts folder, load HTML using web fonts, and ensure fallback fonts are applied.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define paths
            string currentDir = Directory.GetCurrentDirectory();
            string fontsFolder = Path.Combine(currentDir, "fonts");
            string htmlPath = Path.Combine(currentDir, "sample.html");
            string outputPdfPath = Path.Combine(currentDir, "output.pdf");

            // Ensure fonts folder exists
            Directory.CreateDirectory(fontsFolder);

            // Create a placeholder custom font file (in real scenario, place a valid .ttf here)
            string customFontPath = Path.Combine(fontsFolder, "CustomFont.ttf");
            if (!File.Exists(customFontPath))
            {
                // Create an empty file as a placeholder
                using (FileStream fs = File.Create(customFontPath)) { }
            }

            // Write sample HTML that uses the custom font with fallback fonts
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        @font-face {
            font-family: 'CustomFont';
            src: url('CustomFont.ttf');
        }
        body {
            font-family: 'CustomFont', Arial, sans-serif;
            font-size: 24px;
        }
    </style>
</head>
<body>
    <p>Hello, world! This text should use the custom font if available, otherwise fall back to Arial.</p>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Configure Aspose.Html to use the custom fonts folder
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Convert HTML to PDF
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPdfPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}