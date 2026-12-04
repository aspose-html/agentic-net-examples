// Convert HTML content from a memory stream to PDF using PdfSaveOptions with flattening enabled, avoiding intermediate files.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Aspose.Html.IO;

class CustomStreamProvider : ICreateStreamProvider, IDisposable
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
        // No action needed; streams are retained for later use.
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
            string html = "<html><body><h1>Hello, World!</h1></body></html>";

            // Load HTML from a memory stream
            MemoryStream htmlStream = new MemoryStream(Encoding.UTF8.GetBytes(html));
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlStream, "about:blank");

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            // Note: Flattening of PDF content is not exposed in this API version.
            // If a Flatten property existed, it would be set here, e.g., options.Flatten = true;

            // Convert HTML to PDF using an in‑memory stream provider
            CustomStreamProvider provider = new CustomStreamProvider();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

            // Retrieve the generated PDF bytes
            MemoryStream pdfStream = provider.Streams[0];
            pdfStream.Position = 0;
            byte[] pdfBytes = pdfStream.ToArray();

            // Write the PDF to a file (optional, for verification)
            File.WriteAllBytes("output.pdf", pdfBytes);

            Console.WriteLine($"PDF conversion succeeded. Size: {pdfBytes.Length} bytes.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}