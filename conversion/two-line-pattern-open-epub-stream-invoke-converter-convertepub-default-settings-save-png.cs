// Use the two-line pattern to open an EPUB stream and invoke Converter.ConvertEPUB with default settings, saving PNG.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

public class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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

public class Program
{
    public static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            using (Stream epubStream = File.OpenRead(epubPath))
            {
                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                ICreateStreamProvider provider = new MemoryStreamProvider();

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                int index = 0;
                foreach (MemoryStream ms in ((MemoryStreamProvider)provider).Streams)
                {
                    ms.Position = 0;
                    string outputPath = $"page_{index}.png";
                    using (FileStream fileStream = File.Create(outputPath))
                    {
                        ms.CopyTo(fileStream);
                    }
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