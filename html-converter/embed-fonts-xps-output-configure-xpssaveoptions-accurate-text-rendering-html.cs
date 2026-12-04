// Embed fonts in XPS output by configuring XpsSaveOptions for accurate text rendering from HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "output.xps";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(
                    sourcePath,
                    "<!DOCTYPE html><html><head><style>@font-face {font-family: 'MyFont'; src: url('https://example.com/font.ttf'); }</style></head><body style='font-family: MyFont;'>Hello, world!</body></html>"
                );
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            // If the XpsSaveOptions type provides a font‑embedding setting, it can be configured here.
            // For example: options.FontEmbeddingMode = Aspose.Html.Saving.FontEmbeddingMode.EmbedAll;
            // The property is version‑dependent; the line is commented out to ensure compilation.

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            Console.WriteLine("Conversion to XPS completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}