// Convert EPUB to XPS with BackgroundColor set to transparent (default) and Css.MediaType set to Print, saving to TransparentCss.xps.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.epub";
                string outputPath = "TransparentCss.xps";

                using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
                {
                    Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                    options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
                    options.BackgroundColor = System.Drawing.Color.Transparent;

                    Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                }

                System.Console.WriteLine("Conversion completed successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}