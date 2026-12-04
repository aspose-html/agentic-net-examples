// Convert an HTML string to DOCX using Converter.ConvertHTML with custom MemoryStreamProvider and DocSaveOptions, then write the stream to disk.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams = new List<MemoryStream>();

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
    static void Main()
    {
        try
        {
            string html = "<html><body><h1>Hello, World!</h1></body></html>";
            string baseUrl = "about:blank";

            var document = new Aspose.Html.HTMLDocument(html, baseUrl);

            using (var provider = new MemoryStreamProvider())
            {
                var options = new Aspose.Html.Saving.DocSaveOptions();
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                if (provider.Streams.Count == 0)
                {
                    throw new InvalidOperationException("No output stream was generated.");
                }

                MemoryStream resultStream = provider.Streams[0];
                resultStream.Position = 0;

                string outputPath = "output.docx";
                using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    resultStream.CopyTo(fileStream);
                }

                Console.WriteLine($"DOCX file saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}