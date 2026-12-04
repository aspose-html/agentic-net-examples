// Write PDF conversion result to a MemoryStream by implementing ICreateStreamProvider interface.

using System;
using System.IO;
using System.Collections.Generic;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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

    public void ReleaseStream(Stream stream)
    {
        if (stream != null)
        {
            stream.Flush();
        }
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
            // Sample HTML content
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, PDF!</h1></body></html>";
            string baseUrl = "about:blank";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(html, baseUrl);

            // Set PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            // Create custom stream provider
            using (var provider = new MemoryStreamProvider())
            {
                // Convert HTML to PDF using the provider
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                // Retrieve the generated PDF stream
                if (provider.Streams.Count > 0)
                {
                    var pdfStream = provider.Streams[0];
                    pdfStream.Position = 0;
                    byte[] pdfBytes = pdfStream.ToArray();

                    Console.WriteLine($"PDF conversion succeeded. Byte size: {pdfBytes.Length}");
                }
                else
                {
                    Console.WriteLine("No PDF stream was generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}