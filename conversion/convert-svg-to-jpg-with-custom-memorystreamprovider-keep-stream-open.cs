// Convert an SVG file to JPG using custom MemoryStreamProvider while keeping the stream open for further use.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        MemoryStream stream = new MemoryStream();
        _streams.Add(stream);
        return stream;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        return GetStream(name, extension);
    }

    public void ReleaseStream(Stream stream)
    {
        stream.Flush();
    }

    public void Dispose()
    {
        for (int i = _streams.Count - 1; i >= 0; i--)
        {
            _streams[i].Dispose();
        }
        _streams.Clear();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal SVG file
            string svgPath = "sample.svg";
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='green' /></svg>";
            File.WriteAllText(svgPath, svgContent);

            // Prepare the in‑memory stream provider
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                // Set JPEG image save options
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                // Convert SVG to JPEG using the provider
                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, provider);

                // Retrieve the generated JPEG stream
                if (provider.Streams.Count > 0)
                {
                    MemoryStream jpegStream = (MemoryStream)provider.Streams[0];
                    jpegStream.Position = 0;

                    // Save to a file for demonstration
                    using (FileStream file = File.Create("output.jpg"))
                    {
                        jpegStream.CopyTo(file);
                    }

                    // The stream remains open for further use
                    Console.WriteLine($"JPEG generated, size: {jpegStream.Length} bytes (stream still open).");
                }
                else
                {
                    Console.WriteLine("No output streams were created.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}