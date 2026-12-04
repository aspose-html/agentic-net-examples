// Set custom image background color in ImageDevice before converting HTML to BMP to match branding.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            string outputPath = "output.bmp";

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            imgOptions.BackgroundColor = System.Drawing.Color.Bisque;

            var device = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, outputPath);
            var renderer = new Aspose.Html.Rendering.HtmlRenderer();

            renderer.Render(device, document);

            Console.WriteLine("Conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}