// Set a custom font lookup folder using FontsSettings.SetFontsLookupFolder before rendering HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string fontsFolder = "fonts";
            string outputPath = "output.pdf";

            // Sample HTML content that uses a custom font
            string htmlContent = "<!DOCTYPE html><html><head><style>@font-face {font-family: 'MyFont'; src: url('myfont.ttf'); } body {font-family: 'MyFont';}</style></head><body><p>Hello, world!</p></body></html>";

            // Ensure the fonts folder exists (populate with fonts as needed)
            if (!System.IO.Directory.Exists(fontsFolder))
            {
                System.IO.Directory.CreateDirectory(fontsFolder);
            }

            // Create configuration and set custom fonts lookup folder
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load HTML content with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, configuration);

            // Convert HTML to PDF
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed. PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}