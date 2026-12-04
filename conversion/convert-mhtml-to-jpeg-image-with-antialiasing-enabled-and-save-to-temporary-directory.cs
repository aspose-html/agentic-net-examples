// Convert MHTML to JPEG image with ImageSaveOptions.UseAntialiasing enabled and save to a temporary directory.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = Path.Combine(Path.GetTempPath(), "sample.mhtml");
            if (!File.Exists(inputPath))
            {
                string minimalMhtml = "From: <none>\r\nSubject: Sample\r\nMIME-Version: 1.0\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><h1>Hello MHTML</h1></body></html>\r\n------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, minimalMhtml);
            }

            Stream stream = File.OpenRead(inputPath);
            try
            {
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
                options.UseAntialiasing = true;

                string outputPath = Path.Combine(Path.GetTempPath(), "output.jpg");
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                Console.WriteLine("MHTML converted to JPEG successfully: " + outputPath);
            }
            finally
            {
                if (stream != null)
                    stream.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}