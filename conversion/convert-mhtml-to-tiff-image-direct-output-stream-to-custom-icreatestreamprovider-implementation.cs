// Convert MHTML to TIFF image and direct the output stream to a custom ICreateStreamProvider implementation.

using System;
using System.IO;
using System.Collections.Generic;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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

            if (!File.Exists(inputPath))
            {
                string mhtmlContent = "From: <example@example.com>\r\n" +
                                      "Subject: Sample MHTML\r\n" +
                                      "Date: Thu, 1 Jan 1970 00:00:00 +0000\r\n" +
                                      "MIME-Version: 1.0\r\n" +
                                      "Content-Type: multipart/related; boundary=\"----=_NextPart_000_0000\"\r\n\r\n" +
                                      "------=_NextPart_000_0000\r\n" +
                                      "Content-Type: text/html; charset=\"utf-8\"\r\n" +
                                      "Content-Transfer-Encoding: quoted-printable\r\n\r\n" +
                                      "<html><body><h1>Hello MHTML</h1></body></html>\r\n" +
                                      "------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            using (Stream inputStream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                var provider = new MemoryStreamProvider();

                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, provider);

                int index = 0;
                foreach (var ms in provider.Streams)
                {
                    ms.Position = 0;
                    string outputPath = $"output_page_{index}.tiff";
                    using (FileStream fileStream = File.Create(outputPath))
                    {
                        ms.CopyTo(fileStream);
                    }
                    Console.WriteLine($"Saved TIFF page {index} to {outputPath}");
                    index++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}