// Batch convert a collection of EPUB books to TIFF files using a foreach loop and default conversion settings.

using System;
using System.IO;
using System.Collections.Generic;

class CustomStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public IReadOnlyList<MemoryStream> Streams => _streams;

    System.IO.Stream Aspose.Html.IO.ICreateStreamProvider.GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    System.IO.Stream Aspose.Html.IO.ICreateStreamProvider.GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    void Aspose.Html.IO.ICreateStreamProvider.ReleaseStream(System.IO.Stream stream)
    {
        // No action needed for in-memory streams
    }

    void IDisposable.Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Sample collection of EPUB file paths
            string[] epubFiles = new string[]
            {
                "book1.epub",
                "book2.epub"
            };

            foreach (var epubPath in epubFiles)
            {
                using (System.IO.Stream epubStream = System.IO.File.OpenRead(epubPath))
                {
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                    var provider = new CustomStreamProvider();

                    Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                    string baseName = System.IO.Path.GetFileNameWithoutExtension(epubPath);
                    int pageIndex = 1;

                    foreach (var memoryStream in provider.Streams)
                    {
                        memoryStream.Position = 0;
                        string outputPath = $"{baseName}_page{pageIndex}.tiff";
                        using (var fileStream = System.IO.File.Create(outputPath))
                        {
                            memoryStream.CopyTo(fileStream);
                        }
                        pageIndex++;
                    }

                    ((IDisposable)provider).Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}