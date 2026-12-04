// Set DOCX document language property via DocSaveOptions.Language to support localization after conversion.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML input file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>");
            }

            // Define output DOCX path
            string outputPath = "output.docx";

            // Create DOCX save options
            Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();
            // Note: DocSaveOptions does not expose a Language property in the current API,
            // so setting the document language is not supported directly via this class.

            // Convert HTML to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, saveOptions, outputPath);

            Console.WriteLine("Conversion completed successfully. Output file: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}