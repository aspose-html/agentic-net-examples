// Load flyer.html using HTMLDocument, convert to XPS with XpsSaveOptions BackgroundColor LightSalmon using custom MemoryStreamProvider, then write stream_lightsalmon.xps.

using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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
        MemoryStream msPage = new MemoryStream();
        Streams.Add(msPage);
        return msPage;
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
            string htmlPath = "flyer.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<html><body><h1>Sample Flyer</h1></body></html>");
            }

            XpsSaveOptions options = new XpsSaveOptions();
            options.BackgroundColor = System.Drawing.Color.LightSalmon;

            MemoryStreamProvider provider = new MemoryStreamProvider();

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, provider);

            MemoryStream xpsStream = provider.Streams[0];
            xpsStream.Position = 0;

            using (FileStream file = File.Create("stream_lightsalmon.xps"))
            {
                xpsStream.CopyTo(file);
            }

            provider.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}