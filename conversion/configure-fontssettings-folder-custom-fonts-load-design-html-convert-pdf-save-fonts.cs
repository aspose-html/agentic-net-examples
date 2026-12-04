// Configure FontsSettings folder custom_fonts, load design.html, convert to PDF, save fonts.pdf.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure the custom fonts folder exists
            System.IO.Directory.CreateDirectory("custom_fonts");

            // Configure Aspose.HTML to use the custom fonts folder
            var configuration = new Aspose.Html.Configuration();
            var userAgentService = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder("custom_fonts");

            // Load the HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument("design.html", configuration);

            // Convert the HTML document to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(
                document,
                new Aspose.Html.Saving.PdfSaveOptions(),
                "fonts.pdf"
            );

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}