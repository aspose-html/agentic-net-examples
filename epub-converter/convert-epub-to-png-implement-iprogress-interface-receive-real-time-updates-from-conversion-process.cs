// Convert EPUB to PNG and implement IProgress interface to receive real‑time updates from the conversion process.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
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
        // No action needed; streams are kept for later use.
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

class SimpleProgress : IProgress<int>
{
    public void Report(int value)
    {
        Console.WriteLine($"Conversion progress: {value}%");
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputDirectory = "output";

            if (!Directory.Exists(outputDirectory))
                Directory.CreateDirectory(outputDirectory);

            if (!File.Exists(inputPath))
                File.WriteAllBytes(inputPath, new byte[0]); // placeholder file

            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions();
                options.HorizontalResolution = 150;
                options.VerticalResolution = 150;

                var provider = new MemoryStreamProvider();
                var progress = new SimpleProgress();

                // Perform conversion; progress is reported manually after each page.
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                int totalPages = provider.Streams.Count;
                for (int i = 0; i < totalPages; i++)
                {
                    var ms = provider.Streams[i];
                    ms.Position = 0;
                    string outputPath = Path.Combine(outputDirectory, $"page_{i + 1}.png");
                    using (FileStream fileStream = File.Create(outputPath))
                    {
                        ms.CopyTo(fileStream);
                    }

                    int percent = (int)((i + 1) * 100.0 / totalPages);
                    progress.Report(percent);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}