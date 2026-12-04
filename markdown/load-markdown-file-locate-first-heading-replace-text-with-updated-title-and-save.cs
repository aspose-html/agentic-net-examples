// Load a markdown file, locate the first heading, replace its text with "Updated Title", and save.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.md";
            string outputPath = "updated.md";

            // Ensure a sample markdown file exists
            if (!File.Exists(inputPath))
            {
                string sampleContent = "# Original Title\n\nThis is a sample markdown file.";
                File.WriteAllText(inputPath, sampleContent, Encoding.UTF8);
            }

            // Load markdown into a stream
            using (var markdownStream = new MemoryStream(File.ReadAllBytes(inputPath)))
            {
                // Convert markdown to HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Locate the first heading element (h1‑h6)
                Aspose.Html.Dom.Element element = document.QuerySelector("h1, h2, h3, h4, h5, h6");
                if (element != null && element is Aspose.Html.HTMLElement heading)
                {
                    // Replace heading text
                    heading.InnerHTML = "Updated Title";
                }

                // Save the modified document back to markdown
                Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);
            }

            Console.WriteLine("Conversion completed. Updated markdown saved at " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}