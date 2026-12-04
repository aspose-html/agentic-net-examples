// Save the converted website HTML to a specified output directory preserving original folder structure.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output directories
            string inputFolder = "input";
            string outputFolder = "output";

            // Ensure output root exists
            Directory.CreateDirectory(outputFolder);

            // Get all HTML files recursively
            string[] htmlFiles = Directory.GetFiles(inputFolder, "*.html", SearchOption.AllDirectories);

            foreach (string htmlPath in htmlFiles)
            {
                // Compute relative path and corresponding output path with .pdf extension
                string relativePath = Path.GetRelativePath(inputFolder, htmlPath);
                string outputRelativePath = Path.ChangeExtension(relativePath, ".pdf");
                string outputPath = Path.Combine(outputFolder, outputRelativePath);

                // Ensure the output subdirectory exists
                string outputDir = Path.GetDirectoryName(outputPath);
                if (!Directory.Exists(outputDir))
                {
                    Directory.CreateDirectory(outputDir);
                }

                // Load HTML document and convert to PDF
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}