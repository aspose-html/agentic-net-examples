// Convert a Markdown file to XPS with a light gray background color and store the output through an intermediate HTMLDocument.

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
            // Define input markdown file and output XPS file paths
            string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.md");
            string savePath = Path.Combine(Directory.GetCurrentDirectory(), "output.xps");

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a **sample** markdown document.");
            }

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure XPS save options with light gray background
            XpsSaveOptions options = new XpsSaveOptions()
            {
                HorizontalResolution = 300,
                VerticalResolution = 300,
                BackgroundColor = System.Drawing.Color.LightGray
            };

            // Convert HTMLDocument to XPS
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed. XPS saved at: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}