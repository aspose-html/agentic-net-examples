// Convert MHTML to PDF and write the output to a memory stream via custom MemoryStreamProvider.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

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
            string inputPath = "sample.mhtml";

            if (!File.Exists(inputPath))
            {
                // Create a minimal HTML content and save it with .mhtml extension
                File.WriteAllText(inputPath, "<html><body><h1>Hello MHTML</h1></body></html>");
            }

            using (Stream mhtmlStream = File.OpenRead(inputPath))
            {
                var document = new Aspose.Html.HTMLDocument(mhtmlStream, "about:blank");
                var options = new Aspose.Html.Saving.PdfSaveOptions();
                var streamProvider = new MemoryStreamProvider();

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, streamProvider);

                if (streamProvider.Streams.Count > 0)
                {
                    MemoryStream pdfStream = streamProvider.Streams[0];
                    pdfStream.Position = 0;
                    byte[] pdfBytes = pdfStream.ToArray();
                    Console.WriteLine($"PDF conversion successful. Byte size: {pdfBytes.Length}");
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