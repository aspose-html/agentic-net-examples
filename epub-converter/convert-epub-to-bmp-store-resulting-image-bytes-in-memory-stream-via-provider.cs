// Convert EPUB to BMP and store the resulting image bytes in a memory stream via provider.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        MemoryStream ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        MemoryStream ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(Stream stream)
    {
        if (stream != null)
        {
            stream.Flush();
        }
    }

    public void Dispose()
    {
        foreach (MemoryStream ms in Streams)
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
            // Input EPUB file path (replace with an existing file or create one as needed)
            string inputPath = "sample.epub";

            // Open the EPUB file as a stream
            using (Stream epubStream = File.OpenRead(inputPath))
            {
                // Configure image save options for BMP format
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);

                // Create the custom stream provider to capture output streams in memory
                MemoryStreamProvider provider = new MemoryStreamProvider();

                // Convert EPUB to BMP images, storing each page as a separate stream
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                // Ensure at least one image was generated
                if (provider.Streams.Count > 0)
                {
                    // Get the first generated image stream
                    MemoryStream resultStream = provider.Streams[0];
                    resultStream.Position = 0;

                    // Retrieve the image bytes
                    byte[] imageBytes = resultStream.ToArray();

                    // Optionally, write the bytes to a file for verification
                    string outputPath = "output_page_1.bmp";
                    File.WriteAllBytes(outputPath, imageBytes);

                    Console.WriteLine($"EPUB conversion succeeded. First page saved to '{outputPath}'.");
                }
                else
                {
                    Console.WriteLine("No image streams were generated from the EPUB conversion.");
                }

                // Dispose the provider and its streams
                provider.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}