// Set JavaScript handling to Discard, MaxHandlingDepth to 1, and save HTML to a ZIP archive to reduce size.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file (create a minimal sample if it doesn't exist)
            string inputHtmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            if (!File.Exists(inputHtmlPath))
            {
                File.WriteAllText(inputHtmlPath, "<!DOCTYPE html><html><head><title>Sample</title><script>console.log('test');</script></head><body><h1>Hello World</h1></body></html>");
            }

            // Output folder for saved HTML and resources
            string outputFolder = Path.Combine(Path.GetTempPath(), "AsposeHtmlOutput");
            Directory.CreateDirectory(outputFolder);

            // Configure Aspose.HTML
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath, configuration))
            {
                // Set resource handling options: discard JavaScript and limit depth
                Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                saveOptions.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Discard;
                saveOptions.ResourceHandlingOptions.MaxHandlingDepth = 1;

                // Save the document (HTML + resources) to the output folder
                document.Save(outputFolder, saveOptions);
            }

            // Create ZIP archive from the output folder
            string zipPath = Path.Combine(Path.GetTempPath(), "AsposeHtmlOutput.zip");
            if (File.Exists(zipPath))
            {
                File.Delete(zipPath);
            }
            ZipFile.CreateFromDirectory(outputFolder, zipPath, CompressionLevel.Optimal, includeBaseDirectory: false);

            Console.WriteLine($"HTML saved and compressed to ZIP: {zipPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}