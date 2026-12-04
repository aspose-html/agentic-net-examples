// Convert MHTML to JPEG image enabling antialiasing in ImageSaveOptions to improve visual quality.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.mhtml";
                string outputPath = "output.jpg";

                using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    options.UseAntialiasing = true;
                    // Optional: improve resolution
                    // options.HorizontalResolution = 300;
                    // options.VerticalResolution = 300;

                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }

                System.Console.WriteLine("MHTML has been successfully converted to JPEG.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}