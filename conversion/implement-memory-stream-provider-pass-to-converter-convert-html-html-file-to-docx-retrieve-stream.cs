// Implement a MemoryStreamProvider, pass it to Converter.ConvertHTML for an HTML file to DOCX, and retrieve the stream.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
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
        foreach (MemoryStream ms in Streams)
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
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<html><body><p>Hello World</p></body></html>");
            }

            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);
                DocSaveOptions options = new DocSaveOptions();

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                if (provider.Streams.Count > 0)
                {
                    MemoryStream docxStream = provider.Streams[0];
                    docxStream.Position = 0;
                    byte[] docxBytes = docxStream.ToArray();
                    File.WriteAllBytes("output.docx", docxBytes);
                    Console.WriteLine("Conversion succeeded. DOCX saved to output.docx");
                }
                else
                {
                    Console.WriteLine("No output stream was created.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}