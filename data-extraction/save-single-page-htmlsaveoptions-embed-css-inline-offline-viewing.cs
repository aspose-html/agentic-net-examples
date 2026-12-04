// Save a single page with HTMLSaveOptions that embed all CSS resources inline for offline viewing.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample CSS file
            string cssPath = "styles.css";
            File.WriteAllText(cssPath, "body { background-color: #f0f0f0; }");

            // Prepare sample HTML file that references the CSS
            string htmlPath = "sample.html";
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <title>Sample Page</title>
    <link rel=""stylesheet"" href=""styles.css"">
</head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
    <p>This page uses an external CSS file.</p>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document from the file
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Configure save options to embed all resources (including CSS) inline
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.Default = ResourceHandling.Embed;
            options.ResourceHandlingOptions.MaxHandlingDepth = 10;

            // Save the document with embedded resources
            string outputPath = "output.html";
            document.Save(outputPath, options);

            Console.WriteLine("Document saved successfully to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}