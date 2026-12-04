// Use ConvertHTML with ImageRenderingOptions to produce JPG files from a list of remote HTML URLs.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string[] urls = new string[]
            {
                "https://example.com",
                "https://www.wikipedia.org"
            };

            string outputFolder = "OutputImages";
            Directory.CreateDirectory(outputFolder);

            for (int i = 0; i < urls.Length; i++)
            {
                string url = urls[i];
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    string outputPath = Path.Combine(outputFolder, $"page{i}.jpg");
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}