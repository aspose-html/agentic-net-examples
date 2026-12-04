// Open an EPUB stream and generate a DOCX file by applying DocSaveOptions, writing result.epub.docx.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "result.epub.docx";

            using (Stream stream = File.OpenRead(sourcePath))
            {
                DocSaveOptions options = new DocSaveOptions();
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            Console.WriteLine("EPUB conversion to DOCX completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}