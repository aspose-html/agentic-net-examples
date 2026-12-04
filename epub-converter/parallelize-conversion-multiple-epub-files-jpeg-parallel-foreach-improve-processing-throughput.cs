// Parallelize conversion of multiple EPUB files to JPEG using Parallel.ForEach to improve processing throughput.

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider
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

class Program
{
    static void Main()
    {
        try
        {
            string inputDir = Path.Combine(Directory.GetCurrentDirectory(), "InputEpubs");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "OutputJpegs");

            Directory.CreateDirectory(inputDir);
            Directory.CreateDirectory(outputDir);

            // Example: create a minimal EPUB file if none exist (placeholder, not a real EPUB)
            // In real scenarios, place actual .epub files in the InputEpubs folder.
            if (Directory.GetFiles(inputDir, "*.epub").Length == 0)
            {
                string sampleEpubPath = Path.Combine(inputDir, "sample.epub");
                File.WriteAllBytes(sampleEpubPath, new byte[0]); // placeholder empty file
            }

            var epubFiles = Directory.GetFiles(inputDir, "*.epub");

            Parallel.ForEach(epubFiles, epubPath =>
            {
                try
                {
                    using (FileStream epubStream = File.OpenRead(epubPath))
                    using (var provider = new MemoryStreamProvider())
                    {
                        var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                        Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                        for (int i = 0; i < provider.Streams.Count; i++)
                        {
                            var pageStream = provider.Streams[i];
                            pageStream.Position = 0;

                            string outputFileName = $"{Path.GetFileNameWithoutExtension(epubPath)}_page{i + 1}.jpg";
                            string outputPath = Path.Combine(outputDir, outputFileName);

                            using (FileStream fileStream = File.Create(outputPath))
                            {
                                pageStream.CopyTo(fileStream);
                            }
                        }
                    }

                    Console.WriteLine($"Converted '{Path.GetFileName(epubPath)}' successfully.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing '{Path.GetFileName(epubPath)}': {ex.Message}");
                }
            });
        }
        catch (Exception e)
        {
            Console.WriteLine($"Fatal error: {e.Message}");
        }
    }
}