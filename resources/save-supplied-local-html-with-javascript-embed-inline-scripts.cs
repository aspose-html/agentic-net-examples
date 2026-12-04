// Save supplied local HTML with ResourceHandlingOptions.JavaScript set to Embed so supplied local scripts become inline content.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "input");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            string sourcePath = Path.Combine(inputFolder, "sample.html");
            string scriptPath = Path.Combine(inputFolder, "script.js");
            string outputPath = Path.Combine(outputFolder, "result.html");

            // Create a minimal HTML file with a local script reference
            if (!File.Exists(scriptPath))
            {
                File.WriteAllText(scriptPath, "console.log('Hello from embedded script');");
            }

            if (!File.Exists(sourcePath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <script src=""script.js""></script>
</head>
<body>
    <h1>Test Page</h1>
</body>
</html>";
                File.WriteAllText(sourcePath, htmlContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Configure save options to embed JavaScript
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;

            // Save the document with embedded scripts
            document.Save(outputPath, options);

            Console.WriteLine("HTML saved with embedded JavaScript to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}