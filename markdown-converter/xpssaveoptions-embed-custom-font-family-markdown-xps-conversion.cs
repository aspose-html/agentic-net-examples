// Use XpsSaveOptions to embed a custom font family during Markdown to XPS conversion.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown file
            string sourcePath = "sample.md";
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Hello World\nThis is a test of custom font embedding.");
            }

            // Convert Markdown to HTMLDocument
            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Add @font-face rule to embed a custom font
                Aspose.Html.Dom.Element head = document.QuerySelector("head") as Aspose.Html.Dom.Element;
                if (head != null)
                {
                    Aspose.Html.HTMLElement style = document.CreateElement("style") as Aspose.Html.HTMLElement;
                    if (style != null)
                    {
                        // Adjust the font file path as needed; this example uses a placeholder path
                        string fontPath = "file:///C:/Windows/Fonts/arial.ttf";
                        style.TextContent = $"@font-face {{ font-family: 'MyCustomFont'; src: url('{fontPath}'); }}\nbody {{ font-family: 'MyCustomFont'; }}";
                        head.AppendChild(style);
                    }
                }

                // Configure XPS save options (additional settings can be applied here if needed)
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

                // Convert HTMLDocument to XPS with embedded custom font
                string savePath = "output.xps";
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
                Console.WriteLine($"Conversion completed. XPS saved to: {Path.GetFullPath(savePath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}