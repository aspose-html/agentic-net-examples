// Benchmark conversion time for MHTML to GIF using different ImageSaveOptions quality levels.

using System;
using System.IO;
using System.Diagnostics;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample MHTML file
            string inputPath = "sample.mht";
            if (!File.Exists(inputPath))
            {
                string mhtmlContent = 
@"From: <Saved by Aspose>
Subject: Sample MHTML
Date: Thu, 1 Jan 1970 00:00:00 +0000
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello, Aspose!</h1></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            // Benchmark with default options
            string outputPathDefault = "output_default.gif";
            using (FileStream stream = File.OpenRead(inputPath))
            {
                ImageSaveOptions optionsDefault = new ImageSaveOptions(ImageFormat.Gif);
                Stopwatch sw = Stopwatch.StartNew();
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, optionsDefault, outputPathDefault);
                sw.Stop();
                Console.WriteLine($"Default options conversion time: {sw.ElapsedMilliseconds} ms");
            }

            // Benchmark with higher resolution (as a proxy for quality)
            string outputPathHighRes = "output_highres.gif";
            using (FileStream stream = File.OpenRead(inputPath))
            {
                ImageSaveOptions optionsHighRes = new ImageSaveOptions(ImageFormat.Gif);
                optionsHighRes.HorizontalResolution = 300;
                optionsHighRes.VerticalResolution = 300;
                Stopwatch sw = Stopwatch.StartNew();
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, optionsHighRes, outputPathHighRes);
                sw.Stop();
                Console.WriteLine($"High resolution options conversion time: {sw.ElapsedMilliseconds} ms");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}