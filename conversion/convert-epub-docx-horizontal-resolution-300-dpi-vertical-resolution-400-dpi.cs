// Convert EPUB to DOCX with HorizontalResolution 300 dpi and VerticalResolution 400 dpi, saving to H300V400.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "H300V400.docx";

            // Create a placeholder EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            var docOptions = new Aspose.Html.Saving.DocSaveOptions();
            docOptions.HorizontalResolution = 300;
            docOptions.VerticalResolution = 400;

            Aspose.Html.Converters.Converter.ConvertEPUB(inputPath, docOptions, outputPath);

            Console.WriteLine("EPUB successfully converted to DOCX.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}