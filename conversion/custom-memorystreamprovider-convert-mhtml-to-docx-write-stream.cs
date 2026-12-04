// Use custom MemoryStreamProvider to convert MHTML to DOCX and write stream to "docx_stream.docx".

using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
        {
            ms.Dispose();
        }
        _streams.Clear();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "docx_stream.docx";

            // Create a minimal MHTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string mhtmlContent = @"From: <Saved by WebKit>
Subject: 
Date: 
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><p>Hello MHTML</p></body></html>
------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            using (Stream inputStream = File.OpenRead(inputPath))
            using (var provider = new MemoryStreamProvider())
            {
                var options = new Aspose.Html.Saving.DocSaveOptions();
                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, provider);

                if (provider.Streams.Count == 0)
                {
                    Console.WriteLine("No output streams were generated.");
                    return;
                }

                MemoryStream memory = provider.Streams.First() as MemoryStream;
                memory.Seek(0, SeekOrigin.Begin);
                using (FileStream fs = File.Create(outputPath))
                {
                    memory.CopyTo(fs);
                }
            }

            Console.WriteLine("Conversion completed successfully. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}