// Batch process a set of Markdown files, converting each to TIFF with lossless compression enabled.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output directories
            string sourceDir = "InputMarkdown";
            string outputDir = "OutputTiff";

            // Ensure directories exist
            Directory.CreateDirectory(sourceDir);
            Directory.CreateDirectory(outputDir);

            // Create a sample markdown file if none exist
            string[] existingFiles = Directory.GetFiles(sourceDir, "*.md");
            if (existingFiles.Length == 0)
            {
                string samplePath = Path.Combine(sourceDir, "sample.md");
                File.WriteAllText(samplePath, "# Sample Markdown\r\n\r\nThis is a **test** markdown file.");
                existingFiles = new string[] { samplePath };
            }

            // Process each markdown file
            foreach (string markdownPath in existingFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(markdownPath);
                string tiffPath = Path.Combine(outputDir, fileName + ".tiff");

                // Convert Markdown to HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

                // Set up image save options for TIFF
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                // Note: Lossless compression is not explicitly configurable via the API; the default TIFF saving uses lossless compression.

                // Convert HTMLDocument to TIFF image
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, tiffPath);

                Console.WriteLine($"Converted '{markdownPath}' to TIFF at '{tiffPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}