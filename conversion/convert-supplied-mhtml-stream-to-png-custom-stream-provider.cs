// Convert a supplied MHTML stream to PNG using Converter.ConvertMHTML with ImageSaveOptions(ImageFormat.Png) and a custom ICreateStreamProvider.

using System;
using System.IO;
using System.Collections.Generic;

sealed class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams = new List<MemoryStream>();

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
    static void Main()
    {
        try
        {
            // Prepare a sample MHTML file
            string mhtmlPath = "sample.mhtml";
            if (!File.Exists(mhtmlPath))
            {
                string sampleMhtml = @"From: <test@example.com>
Subject: Sample MHTML

<html><body><h1>Hello, MHTML!</h1></body></html>";
                File.WriteAllText(mhtmlPath, sampleMhtml);
            }

            // Open the MHTML stream
            using (Stream inputStream = File.OpenRead(mhtmlPath))
            {
                // Configure image save options for PNG
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

                // Create the custom stream provider
                var provider = new MemoryStreamProvider();

                // Convert MHTML to PNG using the provider
                Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, provider);

                // Retrieve the generated PNG stream and save to a file
                if (provider.Streams.Count > 0)
                {
                    var pngStream = provider.Streams[0];
                    pngStream.Position = 0;
                    using (FileStream fileStream = File.Create("output.png"))
                    {
                        pngStream.CopyTo(fileStream);
                    }
                }

                provider.Dispose();
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}