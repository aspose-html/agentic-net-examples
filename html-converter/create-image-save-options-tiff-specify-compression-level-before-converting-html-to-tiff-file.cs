// Create an ImageSaveOptions for TIFF and specify compression level before converting HTML to TIFF file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "<!DOCTYPE html><html><body><h1>Hello, TIFF!</h1></body></html>");
            }

            string outputPath = "output.tiff";

            var document = new Aspose.Html.HTMLDocument(sourcePath);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            Console.WriteLine("HTML converted to TIFF successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}