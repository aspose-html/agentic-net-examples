// Use a custom ICreateStreamProvider to store GIF output directly into a cloud storage bucket.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private List<MemoryStream> _streams = new List<MemoryStream>();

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
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }

    public Stream GetFirstStream()
    {
        return _streams.Count > 0 ? _streams[0] : null;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file (sample placeholder)
            string epubPath = "sample.epub";
            // Ensure the file exists (create an empty placeholder if missing)
            if (!File.Exists(epubPath))
            {
                File.WriteAllBytes(epubPath, new byte[0]);
            }

            // Output path simulating a cloud storage bucket
            string outputPath = "cloud-bucket/sample.gif";

            // Prepare image save options for GIF format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Create the custom stream provider
            using (var provider = new MemoryStreamProvider())
            {
                // Convert EPUB to GIF using the provider
                using (var epubStream = File.OpenRead(epubPath))
                {
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);
                }

                // Retrieve the generated GIF stream
                Stream gifStream = provider.GetFirstStream();
                if (gifStream != null)
                {
                    gifStream.Position = 0;
                    // Ensure output directory exists
                    string outputDir = Path.GetDirectoryName(outputPath);
                    if (!Directory.Exists(outputDir))
                    {
                        Directory.CreateDirectory(outputDir);
                    }

                    using (FileStream file = File.Create(outputPath))
                    {
                        gifStream.CopyTo(file);
                    }

                    Console.WriteLine($"GIF image saved to simulated cloud bucket: {outputPath}");
                }
                else
                {
                    Console.WriteLine("No GIF stream was generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}