// Convert MHTML to DOCX with PageSetup size Letter, 0.5 in margins, and embed all fonts, then save.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input MHTML file path
            string inputPath = "input.mhtml";
            // Output DOCX file path
            string outputPath = "output.docx";

            // Ensure the input file exists (create a minimal placeholder if not)
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><p>Sample MHTML content</p></body></html>");
            }

            // Open the MHTML file stream
            using (Stream stream = File.OpenRead(inputPath))
            {
                // Configure DOCX save options
                var options = new DocSaveOptions();

                // Set page size to Letter (8.5 x 11 inches)
                var pageSize = new Size(
                    Length.FromInches(8.5),
                    Length.FromInches(11));

                // Set uniform margins of 0.5 inches
                var margin = new Margin(Length.FromInches(0.5));

                // Create page with size and margin
                var page = new Page(pageSize, margin);
                options.PageSetup.AnyPage = page;

                // Embed all fonts
                options.FontEmbeddingRule = FontEmbeddingRule.Full;

                // Convert MHTML to DOCX
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}