// Convert an SVG loaded from a memory stream directly to BMP using ConvertSVG overload with ImageSaveOptions.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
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
        // No action needed; streams are kept for later reading.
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

class Program
{
    static void Main()
    {
        try
        {
            // Sample SVG content
            string svgContent = @"<svg width='100' height='100' xmlns='http://www.w3.org/2000/svg'>
  <circle cx='50' cy='50' r='40' stroke='green' stroke-width='4' fill='yellow' />
</svg>";

            // Load SVG from a memory stream
            byte[] svgBytes = System.Text.Encoding.UTF8.GetBytes(svgContent);
            using (var svgStream = new MemoryStream(svgBytes))
            using (var reader = new StreamReader(svgStream))
            {
                svgStream.Position = 0;
                string svgCode = reader.ReadToEnd();

                // Prepare image save options for BMP format
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);

                // Create a custom stream provider to capture the output in memory
                var provider = new MemoryStreamProvider();

                // Convert SVG to BMP using the overload that accepts SVG code and a stream provider
                Aspose.Html.Converters.Converter.ConvertSVG(svgCode, "about:blank", options, provider);

                // Retrieve the generated BMP bytes from the provider
                if (provider.Streams.Count > 0)
                {
                    var bmpStream = provider.Streams[0];
                    bmpStream.Position = 0;
                    byte[] bmpBytes = bmpStream.ToArray();

                    // Save the BMP to a file for verification
                    string outputPath = "output.bmp";
                    File.WriteAllBytes(outputPath, bmpBytes);
                    Console.WriteLine($"SVG has been converted to BMP and saved to '{outputPath}'.");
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