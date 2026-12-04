// Use ImageSaveOptions to set custom page dimensions of 1200x800 and margins of 5mm before converting EPUB to JPG.

using System;
using System.IO;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.epub";
                string outputPath = "output.jpg";

                using (Stream stream = File.OpenRead(inputPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                    Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                        new Aspose.Html.Drawing.Size(1200, 800),
                        new Aspose.Html.Drawing.Margin(Aspose.Html.Drawing.Unit.FromMillimeters(5))
                    );

                    options.PageSetup.AnyPage = page;

                    Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                }

                Console.WriteLine("EPUB successfully converted to JPG.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}