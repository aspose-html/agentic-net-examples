// Implement a feature that writes conversion logs to a JSON file for downstream processing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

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
        // No action needed; streams are kept for later use.
        if (stream != null)
        {
            stream.Flush();
        }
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
            // Define paths
            string inputPath = "sample.epub";
            string outputPath = "output.xps";
            string logPath = "conversion_log.json";

            // Ensure a minimal sample input file exists
            if (!File.Exists(inputPath))
            {
                // Create an empty EPUB file placeholder (real conversion will fail if content is invalid,
                // but this keeps the example self‑contained)
                using (var fs = File.Create(inputPath))
                {
                    // Write minimal ZIP header for EPUB structure (optional)
                }
            }

            // Open input stream
            using (Stream inputStream = File.OpenRead(inputPath))
            {
                // Prepare save options
                XpsSaveOptions options = new XpsSaveOptions();

                // Create custom stream provider
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Record start time
                    DateTime startTime = DateTime.UtcNow;

                    // Perform conversion
                    Aspose.Html.Converters.Converter.ConvertEPUB(inputStream, options, provider);

                    // Record end time
                    DateTime endTime = DateTime.UtcNow;
                    double durationMs = (endTime - startTime).TotalMilliseconds;

                    // Write first generated stream to output file
                    if (provider.Streams.Count > 0)
                    {
                        MemoryStream firstStream = provider.Streams[0];
                        firstStream.Position = 0;
                        using (FileStream fileOut = File.Create(outputPath))
                        {
                            firstStream.CopyTo(fileOut);
                        }
                    }

                    // Prepare log object
                    var log = new
                    {
                        StartTime = startTime,
                        EndTime = endTime,
                        DurationMilliseconds = durationMs,
                        OutputFile = outputPath
                    };

                    // Serialize log to JSON
                    string json = JsonSerializer.Serialize(log, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(logPath, json);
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