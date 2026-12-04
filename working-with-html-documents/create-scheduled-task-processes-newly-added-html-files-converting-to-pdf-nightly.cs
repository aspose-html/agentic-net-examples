// Create a scheduled task that processes newly added HTML files, converting them to PDF nightly.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output folders
            string inputDir = "InputHtml";
            string outputDir = "OutputPdf";

            // Ensure folders exist
            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            // Create a minimal sample HTML file if none exist
            string sampleHtml = Path.Combine(inputDir, "sample.html");
            if (!File.Exists(sampleHtml))
            {
                File.WriteAllText(sampleHtml, "<html><body><h1>Hello World</h1></body></html>");
            }

            // Process each HTML file in the input folder
            foreach (string htmlPath in Directory.GetFiles(inputDir, "*.html"))
            {
                try
                {
                    // Load the HTML document
                    using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                    {
                        // Determine PDF output path
                        string pdfFileName = Path.GetFileNameWithoutExtension(htmlPath) + ".pdf";
                        string pdfPath = Path.Combine(outputDir, pdfFileName);

                        // Set PDF save options
                        Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

                        // Convert HTML to PDF
                        Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

                        Console.WriteLine($"Converted '{htmlPath}' to '{pdfPath}'.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error converting '{htmlPath}': {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}