// Set IRuntimeService.JavaScriptTimeout to TimeSpan.FromSeconds(5) before loading, load script.html, convert to PDF, save timeout.pdf.

using System;
using System.IO;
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
            // Prepare input and output directories
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Create a minimal HTML file with JavaScript
            string documentPath = Path.Combine(dataDir, "script.html");
            if (!File.Exists(documentPath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Script Test</title>
    <script>
        // Simple script that runs quickly
        console.log('Hello, Aspose.HTML!');
    </script>
</head>
<body>
    <h1>JavaScript Timeout Example</h1>
</body>
</html>";
                File.WriteAllText(documentPath, htmlContent);
            }

            // Define output PDF path
            string savePath = Path.Combine(outputDir, "timeout.pdf");

            // Configure runtime service with JavaScript timeout
            Configuration configuration = new Configuration();
            IRuntimeService runtimeService = configuration.GetService<IRuntimeService>();
            runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(5);

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(documentPath, configuration, new PdfSaveOptions(), savePath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}