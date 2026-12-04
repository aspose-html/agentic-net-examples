// Convert a Markdown file to a DOCX with PageSetup defining landscape orientation and Letter size through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output DOCX file paths
            string sourcePath = "sample.md";
            string outputPath = "output.docx";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown content.");
            }

            // Convert markdown to an intermediate HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare DOCX save options with landscape Letter size
            DocSaveOptions options = new DocSaveOptions();

            // Define page size: Letter (8.5 x 11 inches) in landscape orientation
            Length width = Length.FromInches(11);
            Length height = Length.FromInches(8.5);
            Size pageSize = new Size(width, height);
            Page page = new Page(pageSize);

            // Assign page setup to any page
            options.PageSetup.AnyPage = page;

            // Convert the HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}