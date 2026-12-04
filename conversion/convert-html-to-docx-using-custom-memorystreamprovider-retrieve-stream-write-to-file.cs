// Convert an HTML file to DOCX using a custom MemoryStreamProvider, retrieve the stream, and write it to a file.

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

    public void ReleaseStream(Stream stream) { }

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
            string inputPath = "sample.html";
            string outputPath = "output.docx";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><body><h1>Hello World</h1></body></html>");
            }

            using (var provider = new MemoryStreamProvider())
            {
                var document = new Aspose.Html.HTMLDocument(inputPath);
                var options = new Aspose.Html.Saving.DocSaveOptions();

                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                var docStream = provider.Streams[0];
                docStream.Position = 0;

                using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    docStream.CopyTo(fileStream);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}