// Load sample.html, adjust ImageSaveOptions.Text to enable ligatures, then save PNG as text_custom.png.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string outputPath = "text_custom.png";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath,
                    "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Sample</title></head>" +
                    "<body><p>Sample text with ligatures: fi fl</p></body></html>");
            }

            // Configure image save options for PNG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(
                Aspose.Html.Rendering.Image.ImageFormat.Png);

            // The Text options do not expose a property to enable ligatures in this version of Aspose.HTML.
            // If supported, you could configure it via: options.Text.EnableLigatures = true;

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to PNG with the specified options
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}