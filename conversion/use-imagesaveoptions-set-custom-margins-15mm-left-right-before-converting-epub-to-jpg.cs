// Use ImageSaveOptions to set custom margins of 15mm on left and right before converting EPUB to JPG.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string dataDir = "Data";
            System.IO.Directory.CreateDirectory(dataDir);
            string inputPath = System.IO.Path.Combine(dataDir, "sample.epub");
            string outputPath = System.IO.Path.Combine(dataDir, "output.jpg");

            // Ensure the input EPUB file exists. In a real scenario, place a valid EPUB at the specified path.
            if (!System.IO.File.Exists(inputPath))
            {
                Console.WriteLine($"Input file not found: {inputPath}");
                return;
            }

            using (System.IO.FileStream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.UseAntialiasing = true;

                // Define page size (example: 800x600 pixels) and custom margins: 15mm left and right, 0mm top and bottom.
                Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(800, 600);
                Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Unit.FromMillimeters(15), // left
                    Aspose.Html.Drawing.Unit.FromMillimeters(0),  // top
                    Aspose.Html.Drawing.Unit.FromMillimeters(15), // right
                    Aspose.Html.Drawing.Unit.FromMillimeters(0)   // bottom
                );
                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, margin);
                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, outputPath);
                Console.WriteLine($"Conversion completed. JPEG saved to: {outputPath}");
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}