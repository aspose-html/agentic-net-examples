// Normalize all line endings in the document to LF characters for consistent cross‑platform behavior.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with mixed line endings
            string htmlContent = "<!DOCTYPE html>\r\n<html>\r\n<head>\r\n<title>Sample</title>\r\n</head>\r\n<body>\r\n<p>Hello, World!</p>\r\n</body>\r\n</html>";
            string baseUri = "about:blank";

            // Load the HTML content into an Aspose HTMLDocument
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Save the document to a temporary file
            string tempFile = Path.GetTempFileName();
            document.Save(tempFile, Aspose.Html.Saving.HTMLSaveFormat.Original);

            // Read the saved HTML, normalize line endings to LF, and write to the final output file
            string savedContent = File.ReadAllText(tempFile);
            string normalizedContent = savedContent.Replace("\r\n", "\n").Replace("\r", "\n");

            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "NormalizedOutput.html");
            File.WriteAllText(outputPath, normalizedContent);

            // Clean up temporary file
            File.Delete(tempFile);

            Console.WriteLine($"Normalization complete. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}