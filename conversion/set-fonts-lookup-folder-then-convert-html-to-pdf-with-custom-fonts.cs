// Use FontsSettings.SetFontsLookupFolder(path) to specify a folder, then convert HTML to PDF with custom fonts.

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
            // Define paths
            string fontsFolder = Path.Combine(Directory.GetCurrentDirectory(), "fonts");
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Ensure fonts folder exists
            Directory.CreateDirectory(fontsFolder);

            // Create a minimal HTML file that references a custom font
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <style>
        @font-face {
            font-family: 'CustomFont';
            src: url('fonts/customfont.ttf');
        }
        body {
            font-family: 'CustomFont', sans-serif;
            font-size: 24px;
        }
    </style>
</head>
<body>
    <p>This text should use the custom font if available.</p>
</body>
</html>";
            File.WriteAllText(inputPath, htmlContent);

            // Configure Aspose.HTML to use the custom fonts folder
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, configuration);

            // Set PDF save options (default options are sufficient)
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("Input HTML: " + inputPath);
            Console.WriteLine("Output PDF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}