// Batch convert a directory of HTML files to JPG images with uniform dimensions using ImageDevice.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output folders
            string inputFolder = @"C:\InputHtml";
            string outputFolder = @"C:\OutputJpg";

            // Ensure output directory exists
            Directory.CreateDirectory(outputFolder);

            // Uniform image dimensions (width x height in pixels)
            int imageWidth = 800;
            int imageHeight = 600;

            // Process each HTML file in the input folder
            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                using (var document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    // Configure image rendering options
                    var options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(imageWidth, imageHeight));

                    // Determine output JPEG path
                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".jpg");

                    // Render HTML to JPEG using ImageDevice
                    using (var device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath))
                    {
                        document.RenderTo(device);
                    }
                }
            }

            Console.WriteLine("Batch conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}