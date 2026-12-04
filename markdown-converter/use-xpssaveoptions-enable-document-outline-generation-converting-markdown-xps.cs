// Use XpsSaveOptions to enable document outline generation when converting Markdown to XPS.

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
            string savePath = "output.xps";

            // Create a minimal Markdown file
            File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown file.");

            // Convert Markdown to HTMLDocument
            using (HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Configure XPS save options (default settings)
                XpsSaveOptions options = new XpsSaveOptions();

                // Convert HTMLDocument to XPS
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            }

            Console.WriteLine("Markdown successfully converted to XPS: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}