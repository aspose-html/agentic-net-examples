// Batch convert a mixed collection of HTML and MHTML files to PDF, preserving original filenames.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = "InputFiles";
            string outputDir = "OutputPdf";

            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            // Create sample HTML file if none exist
            string sampleHtmlPath = Path.Combine(inputDir, "sample.html");
            if (!File.Exists(sampleHtmlPath))
            {
                File.WriteAllText(sampleHtmlPath, "<html><body><h1>Sample HTML</h1></body></html>");
            }

            // Create sample MHTML file if none exist
            string sampleMhtmlPath = Path.Combine(inputDir, "sample.mhtml");
            if (!File.Exists(sampleMhtmlPath))
            {
                string mhtmlContent = "From: <Saved by WebKit>\r\nSubject: \r\nDate: \r\nMIME-Version: 1.0\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\nContent-Transfer-Encoding: quoted-printable\r\n\r\n<html><body><h1>Sample MHTML</h1></body></html>\r\n------=_NextPart_000_0000--";
                File.WriteAllText(sampleMhtmlPath, mhtmlContent);
            }

            string[] files = Directory.GetFiles(inputDir);
            foreach (string filePath in files)
            {
                string ext = Path.GetExtension(filePath).ToLowerInvariant();
                if (ext != ".html" && ext != ".htm" && ext != ".mhtml")
                    continue;

                string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(filePath) + ".pdf");

                using (FileStream stream = File.OpenRead(filePath))
                {
                    var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                    if (ext == ".mhtml")
                    {
                        Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
                    }
                    else
                    {
                        var document = new Aspose.Html.HTMLDocument(stream, "about:blank");
                        Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);
                    }
                }

                Console.WriteLine($"Converted '{Path.GetFileName(filePath)}' to PDF.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}