// Load vector.html using HTMLDocument, set format to TIFF, set BackgroundColor to Transparent, convert and save transparent.tiff.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string documentPath = "vector.html";
            if (!File.Exists(documentPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample Vector</title></head>
<body>
<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
  <rect width='200' height='200' fill='red' />
</svg>
</body>
</html>";
                File.WriteAllText(documentPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                options.BackgroundColor = System.Drawing.Color.Transparent;

                string outputPath = "transparent.tiff";
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                Console.WriteLine($"Conversion completed. Output saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}