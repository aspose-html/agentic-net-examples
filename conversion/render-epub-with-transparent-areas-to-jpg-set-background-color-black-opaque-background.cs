// Render an EPUB with transparent areas to JPG, setting ImageSaveOptions.BackgroundColor to black for opaque background.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string outputPath = "output.jpg";

            using (System.IO.FileStream epubStream = System.IO.File.OpenRead(epubPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.BackgroundColor = System.Drawing.Color.Black;
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, outputPath);
            }

            System.Console.WriteLine("EPUB has been rendered to JPEG successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}