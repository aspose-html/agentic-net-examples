// Batch process EPUB files, converting each chapter to a separate PNG for web preview.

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
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Input");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Example: create a minimal EPUB file if none exist
            if (Directory.GetFiles(dataDir, "*.epub").Length == 0)
            {
                string sampleEpubPath = Path.Combine(dataDir, "sample.epub");
                File.WriteAllBytes(sampleEpubPath, new byte[0]); // placeholder empty file
            }

            foreach (string epubPath in Directory.GetFiles(dataDir, "*.epub"))
            {
                using (FileStream epubStream = File.OpenRead(epubPath))
                {
                    var options = new Aspose.Html.Saving.ImageSaveOptions();
                    // Default format is PNG; can set explicitly if needed:
                    // options.ImageFormat = Aspose.Html.Rendering.Image.ImageFormat.Png;

                    using (var provider = new MemoryStreamProvider())
                    {
                        Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                        int chapterIndex = 1;
                        foreach (var ms in provider.Streams)
                        {
                            ms.Position = 0;
                            string outputFileName = $"{Path.GetFileNameWithoutExtension(epubPath)}_chapter{chapterIndex}.png";
                            string outputPath = Path.Combine(outputDir, outputFileName);
                            using (FileStream outFile = File.Create(outputPath))
                            {
                                ms.CopyTo(outFile);
                            }
                            chapterIndex++;
                        }
                    }
                }
            }

            Console.WriteLine("EPUB conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}