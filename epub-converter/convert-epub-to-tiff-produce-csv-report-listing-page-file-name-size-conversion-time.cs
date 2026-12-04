// Convert EPUB to TIFF and produce a CSV report listing each page file name, size, and conversion time.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = AppDomain.CurrentDomain.BaseDirectory;
            string inputPath = Path.Combine(dataDir, "sample.epub");
            string outputDir = Path.Combine(dataDir, "output");
            Directory.CreateDirectory(outputDir);
            string csvPath = Path.Combine(outputDir, "report.csv");

            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (Stream stream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff)
                {
                    Compression = Aspose.Html.Rendering.Image.Compression.None,
                    UseAntialiasing = true,
                    HorizontalResolution = 300,
                    VerticalResolution = 300,
                    BackgroundColor = System.Drawing.Color.White
                };
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 1000),
                    new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

                var provider = new MemoryStreamProvider();

                var start = DateTime.UtcNow;
                Aspose.Html.Converters.Converter.ConvertEPUB(stream, options, provider);
                var end = DateTime.UtcNow;
                var totalDuration = end - start;

                var csvLines = new List<string>();
                csvLines.Add("FileName,SizeBytes,ConversionTimeMs");

                for (int i = 0; i < provider.Streams.Count; i++)
                {
                    var ms = provider.Streams[i];
                    ms.Position = 0;
                    string fileName = $"page_{i + 1}.tiff";
                    string filePath = Path.Combine(outputDir, fileName);
                    using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        ms.CopyTo(fs);
                    }
                    long size = ms.Length;
                    double pageTimeMs = totalDuration.TotalMilliseconds / provider.Streams.Count;
                    csvLines.Add($"{fileName},{size},{pageTimeMs:F2}");
                }

                File.WriteAllLines(csvPath, csvLines);
                Console.WriteLine($"Conversion completed. Report saved to: {csvPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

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
        // No action needed; streams are retained for later use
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