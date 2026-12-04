// Configure DocSaveOptions to enforce OpenXML strict compliance when generating DOCX from MHTML for enterprise standards.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.docx";

            // Create a minimal MHTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalMhtml = "From: test@example.com\r\nSubject: Sample\r\n\r\n<html><body><p>Hello, Aspose.HTML!</p></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalMhtml);
            }

            System.IO.Stream stream = System.IO.File.OpenRead(inputPath);
            Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();

            // Explicitly set the output format to DOCX
            saveOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Note: OpenXML strict compliance is not configurable via DocSaveOptions in Aspose.HTML.

            Aspose.Html.Converters.Converter.ConvertMHTML(stream, saveOptions, outputPath);
            System.Console.WriteLine("MHTML successfully converted to DOCX.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}