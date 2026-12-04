// Use custom MemoryStreamProvider to convert MHTML to XPS with BackgroundColor white and write to "white_bg.xps".

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string contentType)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string contentType, int bufferSize)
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
            string mhtmlPath = "sample.mhtml";
            if (!File.Exists(mhtmlPath))
            {
                string mhtmlContent = "From: <saved by Aspose>\r\nSubject: Sample\r\nContent-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n------=_NextPart_000_0000\r\nContent-Type: text/html; charset=\"utf-8\"\r\n\r\n<html><body><h1>Hello MHTML</h1></body></html>\r\n------=_NextPart_000_0000--";
                File.WriteAllText(mhtmlPath, mhtmlContent);
            }

            using (Stream inputStream = File.OpenRead(mhtmlPath))
            {
                var options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.White;

                using (var provider = new MemoryStreamProvider())
                {
                    Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, provider);

                    if (provider.Streams.Count > 0)
                    {
                        MemoryStream xpsStream = provider.Streams[0];
                        xpsStream.Position = 0;
                        using (FileStream fileStream = new FileStream("white_bg.xps", FileMode.Create, FileAccess.Write))
                        {
                            xpsStream.CopyTo(fileStream);
                        }
                        Console.WriteLine("Conversion completed: white_bg.xps created.");
                    }
                    else
                    {
                        Console.WriteLine("No output stream was generated.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}