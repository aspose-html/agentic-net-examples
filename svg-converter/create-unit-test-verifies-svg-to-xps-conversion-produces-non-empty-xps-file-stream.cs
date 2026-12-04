// Create a unit test that verifies SVG to XPS conversion produces a non‑empty XPS file stream.

using System;
using System.Collections.Generic;
using System.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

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
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            string baseUri = "about:blank";

            // XPS save options
            var options = new Aspose.Html.Saving.XpsSaveOptions();

            // Stream provider to capture output in memory
            using (var provider = new MemoryStreamProvider())
            {
                // Perform SVG to XPS conversion
                Aspose.Html.Converters.Converter.ConvertSVG(svgContent, baseUri, options, provider);

                // Verify that at least one stream was created and is non‑empty
                if (provider.Streams.Count > 0 && provider.Streams[0].Length > 0)
                {
                    Console.WriteLine("Test passed: XPS stream is non‑empty.");
                }
                else
                {
                    Console.WriteLine("Test failed: XPS stream is empty.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}