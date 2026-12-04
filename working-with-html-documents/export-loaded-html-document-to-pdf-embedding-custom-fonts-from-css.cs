// Export a loaded HTML document to PDF while embedding custom fonts specified in CSS.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";
            string fontsFolder = "fonts";

            // Ensure fonts folder and dummy font file exist
            if (!Directory.Exists(fontsFolder))
            {
                Directory.CreateDirectory(fontsFolder);
            }
            string fontPath = Path.Combine(fontsFolder, "CustomFont.ttf");
            if (!File.Exists(fontPath))
            {
                File.WriteAllBytes(fontPath, new byte[0]);
            }

            // Create sample HTML with CSS referencing the custom font
            if (!File.Exists(inputPath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
<style>
@font-face {
    font-family: 'CustomFont';
    src: url('fonts/CustomFont.ttf');
}
body {
    font-family: 'CustomFont';
    font-size: 24px;
}
</style>
</head>
<body>
<p>This text uses a custom embedded font.</p>
</body>
</html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Configure Aspose.Html to look for fonts in the specified folder
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config);

            // Convert to PDF
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}