// Load flyer.html using HTMLDocument, convert to XPS with XpsSaveOptions BackgroundColor Pink using custom MemoryStreamProvider, then write stream_pink.xps.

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
            stream.Position = 0;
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
            string htmlPath = "flyer.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Flyer</title></head><body><h1>Hello World</h1></body></html>");
            }

            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            options.BackgroundColor = System.Drawing.Color.Pink;

            var provider = new MemoryStreamProvider();

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, provider);

            MemoryStream xpsStream = provider.Streams[0];
            xpsStream.Position = 0;

            using (FileStream fileStream = new FileStream("stream_pink.xps", FileMode.Create, FileAccess.Write))
            {
                xpsStream.CopyTo(fileStream);
            }

            provider.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}