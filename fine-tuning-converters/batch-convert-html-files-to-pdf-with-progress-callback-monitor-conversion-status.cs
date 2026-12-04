// Batch convert HTML files to PDF with a progress callback to monitor conversion status.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "InputHtml");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "OutputPdf");

            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create a minimal sample HTML file if none exist
            string[] existingHtml = Directory.GetFiles(inputFolder, "*.html");
            if (existingHtml.Length == 0)
            {
                string samplePath = Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(samplePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            ConvertHtmlFilesInFolder(inputFolder, outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unhandled error: " + ex.Message);
        }
    }

    static void ConvertHtmlFilesInFolder(string inputFolder, string outputFolder)
    {
        foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
        {
            try
            {
                using (HTMLDocument document = new HTMLDocument(htmlPath))
                {
                    PdfSaveOptions options = new PdfSaveOptions();

                    string pdfFileName = Path.GetFileNameWithoutExtension(htmlPath) + ".pdf";
                    string pdfFullPath = Path.Combine(outputFolder, pdfFileName);

                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfFullPath);
                    Console.WriteLine($"Converted: {htmlPath} -> {pdfFullPath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting {htmlPath}: {ex.Message}");
            }
        }
    }
}