// Export every page of an EPUB as individual BMP images using ImageSaveOptions to control per‑page rendering.

public class Program
{
    public static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string outputDir = "output_images";

            System.IO.Directory.CreateDirectory(outputDir);

            using (System.IO.Stream stream = System.IO.File.OpenRead(epubPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputDir);
            }

            System.Console.WriteLine("EPUB pages have been exported as BMP images to: " + outputDir);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}