// Set custom fonts folder, load HTML using local font files, and verify text renders with those fonts.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare custom fonts folder and a dummy font file
            string fontsFolder = Path.Combine(Directory.GetCurrentDirectory(), "CustomFonts");
            Directory.CreateDirectory(fontsFolder);
            string fontPath = Path.Combine(fontsFolder, "CustomFont.ttf");
            if (!File.Exists(fontPath))
            {
                // Create an empty placeholder font file
                File.WriteAllBytes(fontPath, new byte[0]);
            }

            // Prepare sample HTML that uses the custom font
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <style>
        @font-face {
            font-family: 'MyCustomFont';
            src: url('CustomFont.ttf');
        }
        body {
            font-family: 'MyCustomFont';
            font-size: 24px;
        }
    </style>
</head>
<body>
    This text should be rendered with the custom font.
</body>
</html>";
            string htmlFilePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            File.WriteAllText(htmlFilePath, htmlContent);

            // Configure Aspose.HTML to use the custom fonts folder
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlFilePath, configuration);

            // Convert the document to PDF to verify rendering
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            string outputPdfPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}