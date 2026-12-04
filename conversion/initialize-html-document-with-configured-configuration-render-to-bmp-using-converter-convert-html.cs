// Initialize an HTMLDocument with a configured Configuration and render it to BMP using Converter.ConvertHTML.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(
                    inputPath,
                    "<!DOCTYPE html><html><body><h1>Hello, Aspose.HTML!</h1></body></html>"
                );
            }

            var config = new Aspose.Html.Configuration();
            var document = new Aspose.Html.HTMLDocument(inputPath, config);

            var options = new Aspose.Html.Saving.ImageSaveOptions(
                Aspose.Html.Rendering.Image.ImageFormat.Bmp
            );

            string outputPath = "output.bmp";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}