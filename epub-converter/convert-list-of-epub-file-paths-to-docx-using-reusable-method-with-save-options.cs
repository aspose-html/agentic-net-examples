// Convert a list of EPUB file paths to DOCX using a reusable method that accepts save options.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // List of EPUB files to convert
            var epubFiles = new List<string>
            {
                "sample1.epub",
                "sample2.epub"
            };

            // Ensure sample input files exist (create empty placeholders if missing)
            foreach (var epubPath in epubFiles)
            {
                if (!File.Exists(epubPath))
                {
                    File.WriteAllBytes(epubPath, new byte[0]);
                }
            }

            // Output directory
            string outputDir = "Output";
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Reusable save options
            var saveOptions = new Aspose.Html.Saving.DocSaveOptions();
            saveOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Convert each EPUB to DOCX
            foreach (var epubPath in epubFiles)
            {
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(epubPath);
                string outputPath = Path.Combine(outputDir, fileNameWithoutExt + ".docx");

                ConvertEpubToDocx(epubPath, outputPath, saveOptions);
                Console.WriteLine($"Converted '{epubPath}' to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ConvertEpubToDocx(string sourcePath, string outputPath, Aspose.Html.Saving.DocSaveOptions options)
    {
        Aspose.Html.Converters.Converter.ConvertEPUB(sourcePath, options, outputPath);
    }
}