// Use a custom stream provider to write PNG output directly to a file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

sealed class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        // No action needed for in-memory streams
    }

    public void Dispose()
    {
        foreach (var ms in Streams)
        {
            ms.Dispose();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input EPUB file (replace with a valid path)
            using Stream inputStream = File.OpenRead("sample.epub");

            // Configure PNG image save options
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);

            // Create custom stream provider
            using var provider = new MemoryStreamProvider();

            // Convert EPUB to PNG images using the provider
            Aspose.Html.Converters.Converter.ConvertEPUB(inputStream, options, provider);

            // Write each generated image stream to a separate PNG file
            int index = 0;
            foreach (var ms in provider.Streams)
            {
                ms.Position = 0;
                string outputPath = $"output_page_{index}.png";
                using FileStream fileStream = File.Create(outputPath);
                ms.CopyTo(fileStream);
                index++;
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}