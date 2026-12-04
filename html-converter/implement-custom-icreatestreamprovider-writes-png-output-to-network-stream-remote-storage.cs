// Implement a custom ICreateStreamProvider that writes PNG output to a network stream for remote storage.

using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

sealed class NetworkStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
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
        Streams.Clear();
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, Aspose!</h1></body></html>";

            // Create HTML document from content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure image save options for PNG
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Create custom stream provider
            var provider = new NetworkStreamProvider();

            // Convert HTML to PNG images using the provider
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

            // Forward each generated PNG stream to a remote network stream
            foreach (var memoryStream in provider.Streams)
            {
                memoryStream.Position = 0;
                try
                {
                    using (var client = new TcpClient("example.com", 80))
                    using (var networkStream = client.GetStream())
                    {
                        memoryStream.CopyTo(networkStream);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Network transmission failed: " + ex.Message);
                }
            }

            provider.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}