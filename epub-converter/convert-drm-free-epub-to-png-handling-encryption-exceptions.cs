// Convert a DRM‑free EPUB to PNG while handling potential encryption exceptions during the conversion process.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string dataDir = "Data";
            string inputPath = System.IO.Path.Combine(dataDir, "sample.epub");
            string outputPath = System.IO.Path.Combine(dataDir, "output.png");

            if (!System.IO.Directory.Exists(dataDir))
                System.IO.Directory.CreateDirectory(dataDir);

            if (!System.IO.File.Exists(inputPath))
            {
                using (var fs = new System.IO.FileStream(inputPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                {
                    // Placeholder empty EPUB file
                }
            }

            using (var stream = new System.IO.FileStream(inputPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
            }

            System.Console.WriteLine("Conversion completed. Output saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error during EPUB to PNG conversion: " + ex.Message);
        }
    }
}