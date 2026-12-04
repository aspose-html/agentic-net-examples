// Convert an EPUB file to DOCX by writing the output using FileStream with create‑new mode.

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
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "output.docx";

            // Ensure the input file exists (create a minimal placeholder if needed)
            if (!File.Exists(sourcePath))
            {
                File.WriteAllBytes(sourcePath, new byte[] { });
            }

            using Stream inputStream = File.OpenRead(sourcePath);
            var options = new Aspose.Html.Saving.DocSaveOptions();
            using var provider = new MemoryStreamProvider();

            Aspose.Html.Converters.Converter.ConvertEPUB(inputStream, options, provider);

            if (provider.Streams.Count == 0)
                throw new InvalidOperationException("No output stream was generated.");

            var resultStream = provider.Streams[0];
            resultStream.Position = 0;

            using var fileStream = new FileStream(outputPath, FileMode.CreateNew, FileAccess.Write);
            resultStream.CopyTo(fileStream);

            Console.WriteLine("EPUB successfully converted to DOCX.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}