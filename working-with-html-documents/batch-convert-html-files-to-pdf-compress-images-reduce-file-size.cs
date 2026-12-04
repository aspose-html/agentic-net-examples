// Batch convert a set of HTML files to PDF, compressing images to reduce overall file size.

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
            string inputFolder = "InputHtml";
            string outputFolder = "OutputPdf";

            // Ensure input folder exists and contains at least one sample file
            if (!Directory.Exists(inputFolder))
            {
                Directory.CreateDirectory(inputFolder);
                string samplePath = Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(samplePath, "<html><body><h1>Sample</h1><p>This is a sample HTML file.</p></body></html>");
            }

            // Prepare output directory
            Directory.CreateDirectory(outputFolder);

            // Batch convert each HTML file to PDF with image compression
            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                using (HTMLDocument document = new HTMLDocument(htmlPath))
                {
                    PdfSaveOptions options = new PdfSaveOptions();
                    options.JpegQuality = 50; // Reduce JPEG quality to compress images
                    options.HorizontalResolution = 72; // Lower resolution
                    options.VerticalResolution = 72;

                    string outputPath = Path.Combine(outputFolder,
                        Path.GetFileNameWithoutExtension(htmlPath) + ".pdf");

                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}