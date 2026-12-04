// Convert an HTML file to a GIF image using default conversion and store the output in a folder.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputHtmlPath = "input.html";
            string outputFolder = "output";
            System.IO.Directory.CreateDirectory(outputFolder);

            if (!System.IO.File.Exists(inputHtmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><h1>Hello, Aspose!</h1></body></html>";
                System.IO.File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            string outputGifPath = System.IO.Path.Combine(outputFolder, "output.gif");

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputGifPath);
            }

            Console.WriteLine("Conversion completed. GIF saved to: " + outputGifPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}