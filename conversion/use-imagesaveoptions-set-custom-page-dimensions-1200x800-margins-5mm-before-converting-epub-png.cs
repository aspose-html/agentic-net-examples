// Use ImageSaveOptions to set custom page dimensions of 1200x800 and margins of 5mm before converting EPUB to PNG.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                System.String inputPath = "sample.epub";
                System.String outputPath = "output.png";

                System.IO.Stream stream = System.IO.File.OpenRead(inputPath);

                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();

                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(1200, 800),
                    new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromMillimeters(5))
                );

                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);

                stream.Dispose();
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}