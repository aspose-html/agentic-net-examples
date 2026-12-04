// Load an MHTML file and convert it to PNG using ImageSaveOptions with ImageFormat.Png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.png";

            // Create a minimal MHTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string mhtmlContent = "From: <Saved by WebKit>\n" +
                                      "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\n\n" +
                                      "------=_NextPart_000_0000\n" +
                                      "Content-Type: text/html; charset=\"utf-8\"\n\n" +
                                      "<html><body><h1>Hello MHTML</h1></body></html>\n" +
                                      "------=_NextPart_000_0000--";
                System.IO.File.WriteAllText(inputPath, mhtmlContent);
            }

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                System.Console.WriteLine($"MHTML converted to PNG: {outputPath}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}