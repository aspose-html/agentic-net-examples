// Load graphic.html using HTMLDocument, convert to TIFF via custom MemoryStreamProvider, and save stream.tiff.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

sealed class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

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

    public void ReleaseStream(Stream stream) { }

    public void Dispose()
    {
        foreach (var s in Streams)
        {
            s.Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "graphic.html";
            string outputPath = "stream.tiff";

            if (!File.Exists(inputPath))
            {
                string html = "<html><body><h1>Sample Graphic</h1></body></html>";
                File.WriteAllText(inputPath, html);
            }

            var document = new HTMLDocument(inputPath);
            var options = new ImageSaveOptions(ImageFormat.Tiff);
            var provider = new MemoryStreamProvider();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

            if (provider.Streams.Count > 0)
            {
                var tiffStream = provider.Streams[0];
                tiffStream.Position = 0;
                using (var fileStream = File.Create(outputPath))
                {
                    tiffStream.CopyTo(fileStream);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}