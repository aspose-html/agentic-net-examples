// Convert an EPUB to GIF images while keeping the input stream open until conversion completes.

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
{
    private System.Collections.Generic.List<System.IO.MemoryStream> _streams = new System.Collections.Generic.List<System.IO.MemoryStream>();
    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new System.IO.MemoryStream();
        _streams.Add(ms);
        return ms;
    }
    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        var ms = new System.IO.MemoryStream();
        _streams.Add(ms);
        return ms;
    }
    public void ReleaseStream(System.IO.Stream stream)
    {
        // No action needed.
    }
    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }
    public System.Collections.Generic.IReadOnlyList<System.IO.MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        try
        {
            string epubPath = "sample.epub";
            string outputGifPath = "output.gif";

            if (!System.IO.File.Exists(epubPath))
            {
                using (var fs = System.IO.File.Create(epubPath)) { }
            }

            using (var epubStream = System.IO.File.OpenRead(epubPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                using (var provider = new MemoryStreamProvider())
                {
                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);
                    if (provider.Streams.Count > 0)
                    {
                        var gifStream = provider.Streams[0];
                        gifStream.Position = 0;
                        using (var file = System.IO.File.Create(outputGifPath))
                        {
                            gifStream.CopyTo(file);
                        }
                        System.Console.WriteLine("GIF image saved to: " + outputGifPath);
                    }
                    else
                    {
                        System.Console.WriteLine("No GIF streams were generated.");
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