// Configure custom fonts folder, load HTML using Google Fonts, and ensure fallback to local fonts.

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
            // Prepare fonts folder (place your .ttf files here)
            string fontsFolder = Path.Combine(Directory.GetCurrentDirectory(), "fonts");
            Directory.CreateDirectory(fontsFolder);

            // Configure Aspose.HTML to use the custom fonts folder
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Sample HTML that uses a local font with fallback to Google Font
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'>
<link href='https://fonts.googleapis.com/css2?family=Roboto&display=swap' rel='stylesheet'>
<style>
@font-face {
    font-family: 'Open Sans';
    src: url('OpenSans-Regular.ttf');
}
body {
    font-family: 'Open Sans', 'Roboto', sans-serif;
}
</style>
</head>
<body>
<h1>Hello, world!</h1>
<p>This text uses Open Sans with fallback to Roboto from Google Fonts.</p>
</body>
</html>";

            // Write HTML to a temporary file
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            File.WriteAllText(htmlPath, htmlContent);

            // Load HTML document with the custom configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);

            // Convert to PDF
            string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPdf);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("PDF saved to: " + outputPdf);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}