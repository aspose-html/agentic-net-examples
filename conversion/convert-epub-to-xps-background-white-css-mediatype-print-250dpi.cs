// Convert EPUB to XPS with BackgroundColor white, Css.MediaType set to Print, and resolution 250 dpi, saving to WhiteCssRes.xps.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "WhiteCssRes.xps";

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.White;
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
                options.HorizontalResolution = 250;
                options.VerticalResolution = 250;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                System.Console.WriteLine("Conversion completed successfully.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}