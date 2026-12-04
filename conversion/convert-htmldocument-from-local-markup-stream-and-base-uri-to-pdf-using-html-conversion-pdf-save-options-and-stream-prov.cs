// Convert an HTMLDocument constructed from a supplied local markup stream and base URI to PDF using Converter.ConvertHTML with PdfSaveOptions and ICreateStreamProvider.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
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
        // No action needed for in-memory streams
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
    static void Main(string[] args)
    {
        try
        {
            string html = "<!DOCTYPE html><html><body><h1>Hello, PDF!</h1></body></html>";
            string baseUrl = "about:blank";

            // Create a stream from the HTML markup
            MemoryStream htmlStream = new MemoryStream(Encoding.UTF8.GetBytes(html));

            // Load the HTML document from the stream
            HTMLDocument document = new HTMLDocument(htmlStream, baseUrl);

            // Set PDF save options
            PdfSaveOptions options = new PdfSaveOptions();

            // Create the in‑memory stream provider
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                // Convert HTML to PDF using the provider
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                // Retrieve the generated PDF stream
                MemoryStream pdfStream = provider.Streams[0];
                pdfStream.Position = 0;
                byte[] pdfBytes = pdfStream.ToArray();

                // Write PDF to a file
                string outputPath = "output.pdf";
                File.WriteAllBytes(outputPath, pdfBytes);

                Console.WriteLine("PDF conversion succeeded. File saved to: " + Path.GetFullPath(outputPath));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}