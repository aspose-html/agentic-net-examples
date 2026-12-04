// Set ImageSaveOptions.VerticalResolution to 300 DPI and ImageSaveOptions.UseAntialiasing to true, then convert EPUB to JPG.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = "Data";
            string inputPath = System.IO.Path.Combine(dataDir, "sample.epub");
            string outputDir = "Output";
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "output.jpg");

            using (System.IO.FileStream stream = System.IO.File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.VerticalResolution = 300;
                options.UseAntialiasing = true;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                Console.WriteLine("Conversion completed: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}