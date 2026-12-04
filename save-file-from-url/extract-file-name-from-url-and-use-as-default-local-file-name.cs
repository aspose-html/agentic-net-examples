// Extract the file name from the URL and use it as the default local file name.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define the URL to convert
            string url = "https://example.com/index.html";

            // Create output directory
            string outputDir = "output";
            System.IO.Directory.CreateDirectory(outputDir);

            // Load the HTML document from the URL
            var document = new Aspose.Html.HTMLDocument(url);

            // Extract file name from the URL
            var uri = new System.Uri(url);
            string fileName = System.IO.Path.GetFileName(uri.LocalPath);
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = "output.html";
            }

            // Build the full output path
            string outputPath = System.IO.Path.Combine(outputDir, fileName);

            // Save the document locally
            document.Save(outputPath);
            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}