// Create a utility that accepts HTML string and returns a GIF byte array using ImageSaveOptions.

using System;
using System.IO;
using System.Collections.Generic;

public class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();
    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
        {
            ms.Dispose();
        }
        _streams.Clear();
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, GIF!</h1></body></html>";
            byte[] gifBytes = ConvertHtmlToGif(html);
            File.WriteAllBytes("output.gif", gifBytes);
            Console.WriteLine($"GIF generated successfully. Size: {gifBytes.Length} bytes.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static byte[] ConvertHtmlToGif(string html)
    {
        using var provider = new MemoryStreamProvider();
        var document = new Aspose.Html.HTMLDocument(html, "about:blank");
        var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
        Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

        if (provider.Streams.Count == 0)
            return Array.Empty<byte>();

        var stream = provider.Streams[0];
        stream.Position = 0;
        return stream.ToArray();
    }
}