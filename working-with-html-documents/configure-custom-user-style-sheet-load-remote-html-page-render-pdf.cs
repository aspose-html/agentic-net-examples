// Configure a custom user style sheet, load a remote HTML page, and render it to PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration
            Aspose.Html.Configuration configuration = Aspose.Html.Configuration.Create();

            // Set custom user style sheet
            Aspose.Html.Services.IUserAgentService userAgentService = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgentService.UserStyleSheet = "body { background-color: #f0f0f0; }";

            // Load remote HTML page
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://example.com", configuration);

            // Prepare PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert to PDF
            string outputPath = "output.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("PDF successfully created at: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}