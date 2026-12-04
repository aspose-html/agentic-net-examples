// Convert a Markdown file to a DOCX while specifying both HorizontalResolution and VerticalResolution of 250 DPI through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown.");
            }

            string savePath = "output.docx";

            // Convert Markdown to an intermediate HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure DOCX save options with 250 DPI resolution
            DocSaveOptions options = new DocSaveOptions();
            options.HorizontalResolution = 250;
            options.VerticalResolution = 250;

            // Convert the HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Markdown has been successfully converted to DOCX.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}