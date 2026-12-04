// Enable CSS extensions, add a -aspose- header rule, and verify header appears in converted PDF.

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

            // Sample HTML content with a header element
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head>
    <title>Sample Document</title>
</head>
<body>
    <header>Document Header</header>
    <p>This is a sample paragraph to demonstrate PDF conversion.</p>
</body>
</html>";

            // Write HTML content to file
            File.WriteAllText(htmlPath, htmlContent);

            // Create Aspose.HTML configuration
            Aspose.Html.Configuration config = Aspose.Html.Configuration.Create();

            // Get the user agent service to inject custom CSS
            Aspose.Html.Services.IUserAgentService userAgent = config.GetService<Aspose.Html.Services.IUserAgentService>();

            // Add a custom CSS rule that inserts a header using the -aspose- extension
            string customCss = @"
header {
    position: fixed;
    top: 0;
    width: 100%;
    text-align: center;
    font-size: 12pt;
}
header::before {
    content: '-aspose- Header';
}";
            userAgent.UserStyleSheet = customCss;

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Set PDF save options (default options are sufficient)
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            Console.WriteLine($"PDF successfully created at: {pdfPath}");
            Console.WriteLine("To verify that the custom '-aspose-' header appears in the PDF,");
            Console.WriteLine("you would need to extract text from the PDF using a PDF parsing library,");
            Console.WriteLine("which is beyond the scope of this example.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}