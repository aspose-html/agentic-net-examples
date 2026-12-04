// Batch convert mixed HTML and MHTML files to flattened PDFs using a loop with shared PdfSaveOptions.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Input files (mix of HTML and MHTML)
            string[] sourceFiles = new string[]
            {
                "sample1.html",
                "sample2.mhtml"
            };

            // Ensure sample input files exist (create minimal placeholders if needed)
            foreach (var path in sourceFiles)
            {
                if (!File.Exists(path))
                {
                    if (path.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
                    {
                        File.WriteAllText(path, "<!DOCTYPE html><html><body><h1>Sample HTML</h1></body></html>");
                    }
                    else if (path.EndsWith(".mhtml", StringComparison.OrdinalIgnoreCase))
                    {
                        // Minimal MHTML content (single part with HTML)
                        File.WriteAllText(path, "From: <Saved by Aspose.HTML>\nSubject: Sample MHTML\nMIME-Version: 1.0\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\n\n------=_NextPart_000_0000\nContent-Type: text/html; charset=\"utf-8\"\nContent-Transfer-Encoding: quoted-printable\n\n<!DOCTYPE html><html><body><h1>Sample MHTML</h1></body></html>\n------=_NextPart_000_0000--");
                    }
                }
            }

            // Output directory
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            // Shared PDF save options with flattened form fields
            PdfSaveOptions pdfOptions = new PdfSaveOptions
            {
                FormFieldBehaviour = FormFieldBehaviour.Flattened
            };

            // Batch conversion loop
            foreach (string sourcePath in sourceFiles)
            {
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(sourcePath);
                string resultPath = Path.Combine(outputDir, fileNameWithoutExt + ".pdf");

                if (sourcePath.EndsWith(".mhtml", StringComparison.OrdinalIgnoreCase))
                {
                    Aspose.Html.Converters.Converter.ConvertMHTML(sourcePath, pdfOptions, resultPath);
                }
                else
                {
                    Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, pdfOptions, resultPath);
                }

                Console.WriteLine($"Converted '{sourcePath}' to '{resultPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}