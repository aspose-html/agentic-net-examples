// Convert MHTML to PNG image and write the output using a custom ICreateStreamProvider that stores streams in memory.

using System;
using System.Collections.Generic;
using System.IO;

sealed class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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
        // Dispose stored streams if desired
        foreach (var ms in Streams)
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
            // Input MHTML file path
            string inputPath = "sample.mhtml";
            // Output PNG file path
            string outputPath = "output.png";

            // Open input MHTML stream
            using (Stream inputStream = File.OpenRead(inputPath))
            {
                // Configure image save options for PNG format
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

                // Create custom stream provider to capture in-memory output
                var provider = new MemoryStreamProvider();

                // Convert MHTML to PNG using the provider
                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, provider);

                // Retrieve the generated image stream and save to file
                if (provider.Streams.Count > 0)
                {
                    var imageStream = provider.Streams[0];
                    imageStream.Position = 0;
                    using (FileStream file = File.Create(outputPath))
                    {
                        imageStream.CopyTo(file);
                    }

                    Console.WriteLine($"Conversion successful. Image saved to '{outputPath}'.");
                }
                else
                {
                    Console.WriteLine("No image streams were generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}