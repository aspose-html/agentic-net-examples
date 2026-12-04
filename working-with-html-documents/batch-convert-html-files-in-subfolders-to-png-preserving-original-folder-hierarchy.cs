// Batch convert HTML files in subfolders to PNG while preserving original folder hierarchy.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output root folders
            string inputFolder = "InputHtml";
            string outputFolder = "OutputPng";

            // Ensure output root exists
            Directory.CreateDirectory(outputFolder);

            // Get all HTML files recursively
            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html", SearchOption.AllDirectories))
            {
                // Compute relative path to preserve hierarchy
                string relativePath = Path.GetRelativePath(inputFolder, htmlPath);
                string relativeDir = Path.GetDirectoryName(relativePath) ?? string.Empty;

                // Create corresponding output subdirectory
                string outputDir = Path.Combine(outputFolder, relativeDir);
                Directory.CreateDirectory(outputDir);

                // Build output PNG path
                string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(htmlPath) + ".png");

                // Load HTML document and convert to PNG
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}