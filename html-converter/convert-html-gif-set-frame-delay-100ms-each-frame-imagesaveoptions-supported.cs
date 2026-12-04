// Convert HTML to GIF and set frame delay to 100ms for each frame using ImageSaveOptions if supported.

using System;
using System.IO;
using System.Reflection;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string outputPath = "output.gif";

            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Set frame delay to 100ms for each frame if the property is supported
            PropertyInfo frameDelayProp = typeof(Aspose.Html.Saving.ImageSaveOptions).GetProperty("FrameDelay");
            if (frameDelayProp != null && frameDelayProp.CanWrite)
            {
                frameDelayProp.SetValue(options, 100);
            }

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            Console.WriteLine("Conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}