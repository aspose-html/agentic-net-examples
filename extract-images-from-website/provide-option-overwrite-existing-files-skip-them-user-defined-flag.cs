// Provide an option to overwrite existing files or skip them based on a user‑defined flag.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output folders
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "InputHtml");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "OutputPdf");

            // Create folders if they do not exist
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create a sample HTML file if none exist
            string sampleHtmlPath = Path.Combine(inputFolder, "sample.html");
            if (!File.Exists(sampleHtmlPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(sampleHtmlPath, sampleContent);
            }

            // User-defined flag: set to true to overwrite existing PDFs, false to skip them
            bool overwriteExisting = false;

            ConvertHtmlFilesInFolder(inputFolder, outputFolder, overwriteExisting);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ConvertHtmlFilesInFolder(string inputFolder, string outputFolder, bool overwrite)
    {
        // Get all .html files in the input folder
        string[] htmlFiles = Directory.GetFiles(inputFolder, "*.html");

        foreach (string htmlPath in htmlFiles)
        {
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(htmlPath);
            string pdfPath = Path.Combine(outputFolder, fileNameWithoutExt + ".pdf");

            if (File.Exists(pdfPath))
            {
                if (!overwrite)
                {
                    Console.WriteLine($"Skipping existing file: {pdfPath}");
                    continue;
                }
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure PDF save options (default options are sufficient for this example)
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, pdfPath);

            Console.WriteLine($"Converted '{htmlPath}' to '{pdfPath}'.");
        }
    }
}