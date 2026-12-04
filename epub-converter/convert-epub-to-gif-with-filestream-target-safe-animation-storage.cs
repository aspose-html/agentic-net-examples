// Convert EPUB to GIF using a FileStream target to store the generated animation file safely.

using System;
using System.IO;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;

class MemoryMappedStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private List<MemoryMappedFile> files = new List<MemoryMappedFile>();
    private List<Stream> streams = new List<Stream>();

    public Stream GetStream(string path, string extension)
    {
        return GetStream(path, extension, 1024 * 1024);
    }

    public Stream GetStream(string path, string extension, int capacity)
    {
        var mmf = MemoryMappedFile.CreateNew(Guid.NewGuid().ToString(), capacity);
        var stream = mmf.CreateViewStream();
        files.Add(mmf);
        streams.Add(stream);
        return stream;
    }

    public void ReleaseStream(Stream stream)
    {
        int index = streams.IndexOf(stream);
        if (index >= 0)
        {
            streams[index].Dispose();
            files[index].Dispose();
            streams.RemoveAt(index);
            files.RemoveAt(index);
        }
    }

    public void Dispose()
    {
        foreach (var s in streams)
        {
            s.Dispose();
        }
        foreach (var f in files)
        {
            f.Dispose();
        }
    }

    public Stream GetFirstStream()
    {
        return streams.Count > 0 ? streams[0] : null;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.epub";
            string outputPath = "output.gif";

            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                var provider = new MemoryMappedStreamProvider();
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);
                Stream gifStream = provider.GetFirstStream();
                if (gifStream != null)
                {
                    gifStream.Position = 0;
                    using (FileStream file = File.Create(outputPath))
                    {
                        gifStream.CopyTo(file);
                    }
                }
                provider.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}