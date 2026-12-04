// Generate PNG previews of HTML pages at 400 px width for thumbnail galleries.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "thumbnail.png";

                if (!System.IO.File.Exists(inputPath))
                {
                    System.IO.File.WriteAllText(inputPath, "<html><body><h1>Sample</h1><p>This is a thumbnail preview.</p></body></html>");
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

                Aspose.Html.Rendering.Image.ImageRenderingOptions options = new Aspose.Html.Rendering.Image.ImageRenderingOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                options.HorizontalResolution = 96;
                options.VerticalResolution = 96;
                options.UseAntialiasing = true;

                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(400, 600), new Aspose.Html.Drawing.Margin(0, 0, 0, 0));
                options.PageSetup.AnyPage = page;

                Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
                document.RenderTo(device);

                Console.WriteLine("Thumbnail generated at: " + outputPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}