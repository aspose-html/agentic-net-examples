// Convert a Markdown file with lists to XPS by rendering an intermediate HTMLDocument with XPS options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output XPS file paths
            string sourcePath = "sample.md";
            string savePath = "output.xps";

            // Create a minimal markdown file with a list if it doesn't exist
            if (!File.Exists(sourcePath))
            {
                string markdownContent = "# Sample List\n\n- Item 1\n- Item 2\n- Item 3\n";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert markdown to an intermediate HTMLDocument
            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Configure XPS save options
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.White;

                // Convert the HTMLDocument to XPS
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            }

            Console.WriteLine("Conversion completed. XPS saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}