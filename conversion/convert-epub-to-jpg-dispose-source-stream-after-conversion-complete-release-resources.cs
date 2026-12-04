// After converting EPUB to JPG, dispose the source stream after conversion completes to release resources.

using System;
using System.Collections.Generic;
using System.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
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

    public IReadOnlyList<MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        const string inputPath = "sample.epub";
        const string outputPath = "output.jpg";

        try
        {
            // Ensure the input file exists (create a minimal placeholder if needed)
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            // Open the EPUB source stream
            FileStream epubStream = File.OpenRead(inputPath);

            // Set image save options for JPEG format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Create the custom stream provider
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                // Perform the conversion
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Dispose the source stream after conversion completes
                epubStream.Dispose();

                // Retrieve the first generated image stream
                if (provider.Streams.Count > 0)
                {
                    MemoryStream resultStream = provider.Streams[0];
                    resultStream.Position = 0;

                    // Save the image to a file
                    using (FileStream file = File.Create(outputPath))
                    {
                        resultStream.CopyTo(file);
                    }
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