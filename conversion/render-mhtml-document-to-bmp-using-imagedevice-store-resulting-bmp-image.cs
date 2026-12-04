// Render an MHTML document to BMP using ImageDevice and store the resulting BMP image file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.bmp";

            if (!File.Exists(inputPath))
            {
                string mhtmlContent = "From: <Saved by WebKit>\nSubject: Sample\nDate: Thu, 1 Jan 1970 00:00:00 GMT\nMIME-Version: 1.0\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\n\n------=_NextPart_000_0000\nContent-Type: text/html; charset=\"utf-8\"\nContent-Transfer-Encoding: quoted-printable\n\n<html><body><h1>Hello MHTML</h1></body></html>\n------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                var renderingOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
                var device = new Aspose.Html.Rendering.Image.ImageDevice(renderingOptions, outputPath);
                var renderer = new Aspose.Html.Rendering.MhtmlRenderer();
                renderer.Render(device, stream);
            }

            Console.WriteLine($"MHTML rendered to BMP at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}