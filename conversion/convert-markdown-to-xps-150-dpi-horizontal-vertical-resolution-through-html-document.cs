// Convert a Markdown file to XPS with both horizontal and vertical resolutions of 150 dpi and save through an intermediate HTMLDocument.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                System.String sourcePath = "sample.md";
                System.String savePath = "output.xps";

                if (!System.IO.File.Exists(sourcePath))
                {
                    System.IO.File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown content.");
                }

                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions()
                {
                    HorizontalResolution = 150,
                    VerticalResolution = 150,
                    BackgroundColor = System.Drawing.Color.White
                };

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

                System.Console.WriteLine("Conversion completed successfully. XPS saved to: " + savePath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}