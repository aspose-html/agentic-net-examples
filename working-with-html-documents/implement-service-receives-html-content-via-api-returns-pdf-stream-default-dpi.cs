// Implement a service that receives HTML content via API and returns a PDF stream with default DPI.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MyStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        MemoryStream ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        MemoryStream ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (MemoryStream s in Streams)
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
            // Sample HTML content
            string html = "<html><body><h1>Hello, Aspose.HTML!</h1><p>This is a PDF generated from HTML.</p></body></html>";
            string baseUrl = "about:blank";

            // Create HTML document from string content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, baseUrl);

            // Set PDF save options (default DPI is used automatically)
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Use custom stream provider to capture PDF in memory
            MyStreamProvider provider = new MyStreamProvider();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

            // Retrieve the generated PDF stream
            MemoryStream pdfStream = provider.Streams[0];
            pdfStream.Position = 0;
            byte[] pdfBytes = pdfStream.ToArray();

            // Write PDF to a file for demonstration purposes
            string outputPath = "output.pdf";
            File.WriteAllBytes(outputPath, pdfBytes);
            Console.WriteLine($"PDF generated successfully. Saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}