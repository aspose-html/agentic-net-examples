// Create a batch process that converts twenty ZIP archives to JPG with parallel execution.

using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
        // No action needed; streams will be read later.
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
            string baseDir = Path.Combine(Directory.GetCurrentDirectory(), "InputZips");
            Directory.CreateDirectory(baseDir);

            // Create 20 sample ZIP archives each containing a simple HTML file
            for (int i = 1; i <= 20; i++)
            {
                string zipPath = Path.Combine(baseDir, $"sample{i}.zip");
                if (!File.Exists(zipPath))
                {
                    using (var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
                    {
                        var entry = zip.CreateEntry("index.html");
                        using (var writer = new StreamWriter(entry.Open()))
                        {
                            writer.Write($"<html><body><h1>Sample {i}</h1></body></html>");
                        }
                    }
                }
            }

            var zipFiles = Directory.GetFiles(baseDir, "*.zip");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "OutputZips");
            Directory.CreateDirectory(outputDir);

            Parallel.ForEach(zipFiles, zipPath =>
            {
                try
                {
                    // Extract the first HTML entry to a temporary file
                    string tempHtml = Path.GetTempFileName();
                    using (var zip = ZipFile.OpenRead(zipPath))
                    {
                        var htmlEntry = zip.Entries.FirstOrDefault(e => e.FullName.EndsWith(".html", StringComparison.OrdinalIgnoreCase));
                        if (htmlEntry == null)
                        {
                            Console.WriteLine($"No HTML file found in {zipPath}");
                            return;
                        }

                        using (var entryStream = htmlEntry.Open())
                        using (var tempFileStream = File.Create(tempHtml))
                        {
                            entryStream.CopyTo(tempFileStream);
                        }
                    }

                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    var provider = new MemoryStreamProvider();

                    // Convert HTML to JPEG images using a stream provider
                    Aspose.Html.Converters.Converter.ConvertHTML(tempHtml, options, provider);

                    // Create an output ZIP containing the generated JPEG images
                    string outputZipPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(zipPath) + "_images.zip");
                    using (var outZip = ZipFile.Open(outputZipPath, ZipArchiveMode.Create))
                    {
                        int index = 0;
                        foreach (var ms in provider.Streams)
                        {
                            ms.Position = 0;
                            var entry = outZip.CreateEntry($"page{index}.jpg");
                            using (var entryStream = entry.Open())
                            {
                                ms.CopyTo(entryStream);
                            }
                            index++;
                        }
                    }

                    // Cleanup temporary files and provider
                    File.Delete(tempHtml);
                    provider.Dispose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {zipPath}: {ex.Message}");
                }
            });

            Console.WriteLine("Batch conversion completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}