// Convert an SVG file to JPG using custom MemoryStreamProvider while keeping the stream open for further processing, then close.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        return GetStream(name, extension);
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        stream.Flush();
    }

    public IReadOnlyList<MemoryStream> Streams => _streams;

    public void Dispose()
    {
        for (int i = _streams.Count - 1; i >= 0; i--)
        {
            _streams[i].Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG content
            string svgContent = @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
            string baseUri = "about:blank";

            // Set JPEG output options
            var imageOptions = new Aspose.Html.Saving.ImageSaveOptions(
                Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Convert SVG to JPEG using the custom memory stream provider
            using (var provider = new MemoryStreamProvider())
            {
                Aspose.Html.Converters.Converter.ConvertSVG(
                    svgContent,
                    baseUri,
                    imageOptions,
                    provider);

                // Ensure the stream is ready for reading
                if (provider.Streams.Count > 0)
                {
                    var jpegStream = provider.Streams[0];
                    jpegStream.Seek(0, SeekOrigin.Begin);

                    // Save the JPEG to a file for further processing
                    using (var fileStream = File.Create("output.jpg"))
                    {
                        jpegStream.CopyTo(fileStream);
                    }

                    Console.WriteLine("SVG has been successfully converted to JPEG and saved as 'output.jpg'.");
                }
                else
                {
                    Console.WriteLine("No output stream was generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}