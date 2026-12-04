// Stream EPUB content from a network source into a MemoryStream before converting it to a GIF.

using System;
using System.IO;
using System.Net.Http;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Converters;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
{
    private System.Collections.Generic.List<System.IO.MemoryStream> _streams = new System.Collections.Generic.List<System.IO.MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        return GetStream(name, extension, 0);
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new System.IO.MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        if (stream != null)
        {
            stream.Flush();
        }
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }

    public System.IO.Stream GetFirstStream()
    {
        return _streams.Count > 0 ? (System.IO.Stream)_streams[0] : null;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string epubUrl = "https://example.com/sample.epub";
            string outputPath = "output.gif";

            using (var httpClient = new System.Net.Http.HttpClient())
            {
                using (var response = httpClient.GetAsync(epubUrl).Result)
                {
                    response.EnsureSuccessStatusCode();
                    using (var networkStream = response.Content.ReadAsStreamAsync().Result)
                    {
                        var epubMemory = new System.IO.MemoryStream();
                        networkStream.CopyTo(epubMemory);
                        epubMemory.Position = 0;

                        var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                        var provider = new MemoryStreamProvider();

                        Aspose.Html.Converters.Converter.ConvertEPUB(epubMemory, options, provider);

                        var gifStream = provider.GetFirstStream();
                        if (gifStream != null)
                        {
                            gifStream.Position = 0;
                            using (var file = System.IO.File.Create(outputPath))
                            {
                                gifStream.CopyTo(file);
                            }
                            System.Console.WriteLine("GIF saved to " + outputPath);
                        }
                        else
                        {
                            System.Console.WriteLine("No GIF stream was generated.");
                        }

                        provider.Dispose();
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}