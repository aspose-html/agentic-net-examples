// Set IUserAgentService.UserStyleSheet to CSS text, load themed.html with that Configuration, and enable UseAntialiasing, convert to GIF, and save themed_antialias.gif.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "themed.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>");
            }

            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                Aspose.Html.Services.IUserAgentService userAgentService =
                    config.GetService<Aspose.Html.Services.IUserAgentService>();
                userAgentService.UserStyleSheet = "body { background: #f0f0f0; }";

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, config))
                {
                    Aspose.Html.Saving.ImageSaveOptions options =
                        new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                    options.UseAntialiasing = true;

                    string outputPath = "themed_antialias.gif";
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                    Console.WriteLine("Conversion completed: " + outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}