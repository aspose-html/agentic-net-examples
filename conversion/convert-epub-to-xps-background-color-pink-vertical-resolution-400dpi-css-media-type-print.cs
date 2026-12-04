// Convert EPUB to XPS with BackgroundColor pink, VerticalResolution 400 dpi, and Css.MediaType set to Print, saving to PinkBgResCss.xps.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.epub";
                string outputPath = "PinkBgResCss.xps";

                System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.Pink;
                options.VerticalResolution = 400;
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}