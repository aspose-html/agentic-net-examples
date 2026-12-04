// Implement an asynchronous version of the extraction routine to improve scalability.

using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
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
    static async Task Main(string[] args)
    {
        try
        {
            // Input EPUB file path (sample file)
            string inputPath = "sample.epub";
            // Ensure the sample file exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Output XPS file path
            string outputPath = "output.xps";

            // Log file path
            string logPath = "conversion.log";

            // Open input stream
            using (Stream inputStream = File.OpenRead(inputPath))
            {
                // Save options for XPS
                var options = new Aspose.Html.Saving.XpsSaveOptions();

                // Custom stream provider to capture in-memory output
                using (var provider = new MemoryStreamProvider())
                {
                    // Record start time
                    var stopwatch = Stopwatch.StartNew();

                    // Perform conversion asynchronously
                    await Task.Run(() =>
                        Aspose.Html.Converters.Converter.ConvertEPUB(inputStream, options, provider)
                    );

                    // Record end time
                    stopwatch.Stop();
                    string durationLog = $"Conversion completed in {stopwatch.Elapsed}" + Environment.NewLine;
                    File.AppendAllText(logPath, durationLog);

                    // Write the first generated memory stream to the output file
                    if (provider.Streams.Count > 0)
                    {
                        var firstStream = provider.Streams[0];
                        firstStream.Position = 0;
                        using (var fileStream = File.Create(outputPath))
                        {
                            firstStream.CopyTo(fileStream);
                        }
                        File.AppendAllText(logPath, $"Output written to {outputPath}" + Environment.NewLine);
                    }
                    else
                    {
                        File.AppendAllText(logPath, "No output streams were generated." + Environment.NewLine);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}