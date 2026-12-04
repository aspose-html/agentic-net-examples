// Convert MHTML to PDF and use custom MemoryStreamProvider to capture PDF bytes in memory.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    public System.Collections.Generic.List<System.IO.MemoryStream> Streams { get; } = new System.Collections.Generic.List<System.IO.MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new System.IO.MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new System.IO.MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        if (stream != null)
        {
            stream.Flush();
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
            // Prepare a minimal MHTML file
            string inputPath = "sample.mht";
            if (!System.IO.File.Exists(inputPath))
            {
                string mhtmlContent = 
@"Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""

<html><body><h1>Hello from MHTML</h1></body></html>
------=_NextPart_000_0000--";
                System.IO.File.WriteAllText(inputPath, mhtmlContent);
            }

            // Open the MHTML file as a stream
            using (var mhtmlStream = System.IO.File.OpenRead(inputPath))
            {
                // Load the document from the MHTML stream
                var document = new Aspose.Html.HTMLDocument(mhtmlStream, "about:blank");

                // Set PDF save options
                var options = new Aspose.Html.Saving.PdfSaveOptions();

                // Create the custom memory stream provider
                var provider = new MemoryStreamProvider();

                // Convert HTML (loaded from MHTML) to PDF using the provider
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                // Retrieve the PDF bytes from the provider
                System.IO.MemoryStream pdfStream = provider.Streams[0];
                pdfStream.Position = 0;
                byte[] pdfBytes = pdfStream.ToArray();

                // Optionally write the PDF to a file for verification
                string outputPath = "output.pdf";
                System.IO.File.WriteAllBytes(outputPath, pdfBytes);

                Console.WriteLine($"PDF conversion successful. Bytes written: {pdfBytes.Length}");
                Console.WriteLine($"PDF saved to: {System.IO.Path.GetFullPath(outputPath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}