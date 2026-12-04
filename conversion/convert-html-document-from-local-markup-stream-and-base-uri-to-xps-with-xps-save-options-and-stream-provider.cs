// Convert an HTMLDocument constructed from a supplied local markup stream and base URI to XPS using Converter.ConvertHTML with XpsSaveOptions and ICreateStreamProvider.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string contentType)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string contentType, int bufferSize)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        if (stream != null)
        {
            stream.Position = 0;
        }
    }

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
            // Sample HTML content and base URI
            string htmlContent = "<!DOCTYPE html><html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            string baseUri = "about:blank";

            // Create HTMLDocument from markup string and base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Prepare XPS save options
            var options = new Aspose.Html.Saving.XpsSaveOptions();

            // Create stream provider for in‑memory output
            using var provider = new MemoryStreamProvider();

            // Convert HTMLDocument to XPS using the provider
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

            // Retrieve the generated XPS stream
            if (provider.Streams.Count == 0)
                throw new InvalidOperationException("No XPS stream was generated.");

            var xpsStream = provider.Streams[0];
            xpsStream.Position = 0;

            // Save the XPS to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.xps");
            File.WriteAllBytes(outputPath, xpsStream.ToArray());

            Console.WriteLine($"XPS file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}