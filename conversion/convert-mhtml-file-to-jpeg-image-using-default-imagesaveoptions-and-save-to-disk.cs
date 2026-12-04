// Convert an MHTML file to a JPEG image using default ImageSaveOptions and save to disk.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.mhtml";
            string outputPath = "output.jpg";

            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            System.Console.WriteLine("MHTML has been successfully converted to JPEG.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}