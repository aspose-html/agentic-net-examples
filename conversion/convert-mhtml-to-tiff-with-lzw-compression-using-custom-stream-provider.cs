// Convert MHTML to TIFF image while setting ImageSaveOptions.Compression to LZW and using custom stream provider for output.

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
        // No action needed for in‑memory streams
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
            // Prepare input MHTML file (minimal sample)
            string inputPath = "sample.mhtml";
            if (!File.Exists(inputPath))
            {
                string minimalMhtml = @"From: <Saved by WebKit>
Subject: Sample MHTML
Date: Thu, 1 Jan 1970 00:00:00 GMT
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""; type=""text/html""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello, MHTML!</h1></body></html>

------=_NextPart_000_0000--";
                File.WriteAllText(inputPath, minimalMhtml);
            }

            // Ensure output directory exists
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            // Open the source MHTML stream
            using (Stream inputStream = File.OpenRead(inputPath))
            {
                // Configure image save options for TIFF with LZW compression
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                // Set compression if the property exists
                options.Compression = Aspose.Html.Rendering.Image.Compression.LZW;

                // Create custom stream provider
                using (var provider = new MemoryStreamProvider())
                {
                    // Convert MHTML to TIFF images using the provider
                    Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, provider);

                    // Save each generated page stream to a separate TIFF file
                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        var ms = provider.Streams[i];
                        ms.Position = 0;
                        string outputPath = Path.Combine(outputDir, $"output_page_{i + 1}.tiff");
                        using (FileStream fileStream = File.Create(outputPath))
                        {
                            ms.CopyTo(fileStream);
                        }
                    }
                }
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}