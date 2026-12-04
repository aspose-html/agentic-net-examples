// Enable CSS extensions, add a custom -aspose- margin rule, then convert the HTML to PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file with a class that will use the custom CSS rule
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <title>Sample Document</title>
</head>
<body>
    <div class='aspose-margin'>
        <p>Hello, Aspose.HTML!</p>
    </div>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Create configuration and enable custom CSS rule via UserAgentService
            Aspose.Html.Configuration config = Aspose.Html.Configuration.Create();
            Aspose.Html.Services.IUserAgentService userAgent = config.GetService<Aspose.Html.Services.IUserAgentService>();
            // Custom CSS rule that applies a 1-inch margin to elements with class 'aspose-margin'
            userAgent.UserStyleSheet = ".aspose-margin { margin: 1in; }";

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Set up PDF save options with page size and margin
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Define page size (A4) and margin (1 inch) using Aspose.Html.Drawing types
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromInches(8.27f),
                Aspose.Html.Drawing.Unit.FromInches(11.69f));

            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromInches(1f));

            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}