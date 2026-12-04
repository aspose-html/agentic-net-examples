// Write code to convert HTML to DOCX and return the result as a byte array for APIs.

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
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
        // No action needed; streams are retained for later reading.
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
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello World</h1><p>This is a sample document.</p></body></html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set DOCX save options
            var saveOptions = new Aspose.Html.Saving.DocSaveOptions();
            saveOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // In‑memory stream provider
            using var provider = new MemoryStreamProvider();

            // Convert HTML to DOCX into the provider
            Aspose.Html.Converters.Converter.ConvertHTML(document, saveOptions, provider);

            // Retrieve the generated DOCX as a byte array
            if (provider.Streams.Count > 0)
            {
                var memory = provider.Streams.First();
                memory.Seek(0, SeekOrigin.Begin);
                byte[] docxBytes = memory.ToArray();
                Console.WriteLine($"DOCX conversion successful. Byte array length: {docxBytes.Length}");
                // The byte array 'docxBytes' can now be returned from an API method.
            }
            else
            {
                Console.WriteLine("No output streams were generated.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}