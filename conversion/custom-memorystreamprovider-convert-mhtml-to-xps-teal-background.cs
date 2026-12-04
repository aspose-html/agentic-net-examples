// Use custom MemoryStreamProvider to convert MHTML to XPS with BackgroundColor teal, then write to "teal.xps".

using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string contentType)
    {
        MemoryStream ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string contentType, int bufferSize)
    {
        MemoryStream ms = new MemoryStream();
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
            // Prepare a minimal MHTML file if it does not exist
            string mhtmlPath = "sample.mhtml";
            if (!File.Exists(mhtmlPath))
            {
                string minimalMhtml = @"From: <Saved by WebKit>
Subject: Sample MHTML
Date: Mon, 01 Jan 2021 00:00:00 +0000
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""; type=""text/html""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello, MHTML!</h1></body></html>

------=_NextPart_000_0000--";
                File.WriteAllText(mhtmlPath, minimalMhtml);
            }

            using (Stream inputStream = File.OpenRead(mhtmlPath))
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.Teal;

                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, provider);

                if (provider.Streams.Count > 0)
                {
                    MemoryStream xpsStream = provider.Streams[0];
                    xpsStream.Position = 0;
                    using (FileStream fileStream = File.Create("teal.xps"))
                    {
                        xpsStream.CopyTo(fileStream);
                    }
                    Console.WriteLine("Conversion completed. Output saved to teal.xps");
                }
                else
                {
                    Console.WriteLine("No output stream was generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}