// Store MHTML-to-PNG conversion result in memory using a custom stream provider before persisting as output.png.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

sealed class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var ms in Streams)
        {
            ms.Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal MHTML file
            string mhtmlPath = "sample.mhtml";
            string mhtmlContent = "From: <Saved by Aspose>\r\nSubject: Test\r\nMIME-Version: 1.0\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><h1>Hello MHTML</h1></body></html>\r\n------=_NextPart_000_0000--";
            File.WriteAllText(mhtmlPath, mhtmlContent);

            // Open the MHTML file as a stream
            using (Stream inputStream = File.OpenRead(mhtmlPath))
            {
                // Configure image save options for PNG
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

                // Create the custom stream provider
                var provider = new MemoryStreamProvider();

                // Perform MHTML to PNG conversion, storing result in memory
                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, provider);

                // Persist the first generated PNG stream to a file
                if (provider.Streams.Count > 0)
                {
                    var pngStream = provider.Streams[0];
                    pngStream.Position = 0;
                    using (FileStream fileStream = File.Create("output.png"))
                    {
                        pngStream.CopyTo(fileStream);
                    }
                }

                provider.Dispose();
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}