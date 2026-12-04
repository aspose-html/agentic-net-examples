// Set a maximum file size limit for individual HTML outputs to manage storage constraints.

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
            // Define maximum allowed file size (in bytes)
            const long maxFileSize = 100 * 1024; // 100 KB

            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Load HTML from string (using two‑argument constructor)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure save options (example: limit resource handling depth)
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Output file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

            // Save the document
            document.Save(outputPath, options);

            // Verify file size
            FileInfo fileInfo = new FileInfo(outputPath);
            if (fileInfo.Length > maxFileSize)
            {
                Console.WriteLine($"Warning: The generated HTML file size ({fileInfo.Length} bytes) exceeds the limit of {maxFileSize} bytes.");
                // Optional: take action such as deleting the oversized file
                // File.Delete(outputPath);
            }
            else
            {
                Console.WriteLine($"HTML file saved successfully. Size: {fileInfo.Length} bytes.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}