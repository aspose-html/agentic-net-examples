// Convert EPUB to TIFF by opening a FileStream and passing it to Converter.ConvertEPUB with options.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    private List<MemoryStream> _streams = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
    }

    public Stream GetStream(string name, string extension, int page)
    {
        MemoryStream ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }

    public IReadOnlyList<MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        string epubPath = "sample.epub";
        string outputDir = "output";

        try
        {
            Directory.CreateDirectory(outputDir);

            using (Stream epubStream = File.OpenRead(epubPath))
            {
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
                MemoryStreamProvider provider = new MemoryStreamProvider();

                try
                {
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    for (int i = 0; i < provider.Streams.Count; i++)
                    {
                        MemoryStream ms = provider.Streams[i];
                        ms.Position = 0;
                        string outPath = Path.Combine(outputDir, $"page_{i + 1}.tiff");
                        using (FileStream fileStream = File.Create(outPath))
                        {
                            ms.CopyTo(fileStream);
                        }
                    }
                }
                finally
                {
                    provider.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}