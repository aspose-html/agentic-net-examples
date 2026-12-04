// Convert an EPUB to BMP images with white background color using ImageSaveOptions.BackgroundColor.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.epub";
                string outputFolder = "output_images";

                if (!System.IO.Directory.Exists(outputFolder))
                {
                    System.IO.Directory.CreateDirectory(outputFolder);
                }

                using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                    options.BackgroundColor = System.Drawing.Color.White;
                    options.UseAntialiasing = true;
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;

                    Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputFolder);
                }

                System.Console.WriteLine("EPUB conversion to BMP images completed successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error during conversion: " + ex.Message);
            }
        }
    }
}