// Load an HTML file with external JavaScript and ensure scripts execute during PDF rendering using default options.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML and external JavaScript files
            string htmlPath = "sample.html";
            string jsPath = "script.js";
            string outputPdfPath = "output.pdf";

            // Write external JavaScript that modifies the page
            File.WriteAllText(jsPath, "document.body.innerHTML = '<h1>Hello from external script</h1>';");

            // Write HTML that references the external script
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Script Test</title>
</head>
<body>
    <script src=""script.js""></script>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Enable script execution in the configuration
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, config);

            // Use default PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF, ensuring scripts are executed
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPdfPath);

            Console.WriteLine("PDF conversion completed successfully. Output file: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}