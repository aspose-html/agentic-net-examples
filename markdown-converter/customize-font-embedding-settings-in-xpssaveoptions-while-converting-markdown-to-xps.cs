// Customize the font embedding settings in XpsSaveOptions while converting Markdown to XPS format.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Input markdown file path
                string sourcePath = "sample.md";
                // Output XPS file path
                string savePath = "output.xps";

                // Create a minimal markdown file if it does not exist
                if (!System.IO.File.Exists(sourcePath))
                {
                    System.IO.File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown content.");
                }

                // Convert Markdown to HTMLDocument
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

                // Configure XpsSaveOptions
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.White;
                // Note: Font embedding settings are not available in XpsSaveOptions.

                // Convert HTMLDocument to XPS
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

                System.Console.WriteLine("Markdown has been successfully converted to XPS.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}