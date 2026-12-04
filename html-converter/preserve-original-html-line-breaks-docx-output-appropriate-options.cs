// Preserve original HTML line breaks in DOCX output by setting appropriate options in DocSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "output.docx";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string htmlContent = "<!DOCTYPE html>\n<html>\n<head>\n<title>Sample</title>\n</head>\n<body>\n<p>Line1</p>\n<p>Line2</p>\n</body>\n</html>";
                File.WriteAllText(sourcePath, htmlContent);
            }

            // Configure DOCX save options
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
            // Note: Aspose.HTML does not expose a specific property for preserving original line breaks.
            // The conversion retains line breaks by default.

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);

            Console.WriteLine($"Conversion completed. DOCX saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}