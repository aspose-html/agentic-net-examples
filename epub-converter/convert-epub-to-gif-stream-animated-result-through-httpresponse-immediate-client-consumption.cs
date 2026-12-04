// Convert EPUB to GIF and stream the animated result through an HttpResponse for immediate client consumption.

using System;
using System.IO;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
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
        foreach (var s in _streams)
        {
            s.Dispose();
        }
        _streams.Clear();
    }

    public MemoryStream GetFirstStream()
    {
        return _streams.Count > 0 ? _streams[0] : null;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file (ensure this file exists in the working directory)
            string epubPath = "sample.epub";
            if (!File.Exists(epubPath))
            {
                Console.WriteLine($"EPUB file not found: {epubPath}");
                return;
            }

            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                // Configure GIF image save options
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

                // Create the custom stream provider to capture the output in memory
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert EPUB to animated GIF, output goes to the provider
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    // Retrieve the generated GIF stream
                    MemoryStream gifStream = provider.GetFirstStream();
                    if (gifStream == null)
                    {
                        Console.WriteLine("No GIF stream was generated.");
                        return;
                    }

                    gifStream.Position = 0;
                    byte[] gifBytes = gifStream.ToArray();

                    // Simulate sending the GIF via an HTTP response
                    var response = new HttpResponseMessage(System.Net.HttpStatusCode.OK);
                    response.Content = new ByteArrayContent(gifBytes);
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue("image/gif");

                    Console.WriteLine($"HTTP response prepared with GIF content. Length: {gifBytes.Length} bytes.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}