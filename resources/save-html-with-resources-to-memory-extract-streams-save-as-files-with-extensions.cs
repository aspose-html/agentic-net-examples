// Save HTML with resources to memory, then extract each stream and save as a file with its extension.

using System;
using System.IO;
using System.Collections.Generic;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams = new List<MemoryStream>();
    public List<string> Extensions = new List<string>();

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        Extensions.Add(extension.StartsWith(".") ? extension : "." + extension);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        Extensions.Add(extension.StartsWith(".") ? extension : "." + extension);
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
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            string html = "<html><body><h1>Hello, Aspose.HTML!</h1><img src='https://via.placeholder.com/150'></body></html>";
            string baseUri = "about:blank";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, baseUri))
            {
                var provider = new MemoryStreamProvider();
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                for (int i = 0; i < provider.Streams.Count; i++)
                {
                    MemoryStream stream = provider.Streams[i];
                    string ext = provider.Extensions[i];
                    stream.Seek(0, SeekOrigin.Begin);
                    string outputPath = Path.Combine(outputDir, $"resource_{i}{ext}");
                    using (FileStream fs = File.Create(outputPath))
                    {
                        stream.CopyTo(fs);
                    }
                    Console.WriteLine($"Saved stream {i} to {outputPath}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}