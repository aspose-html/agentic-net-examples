// Convert EPUB to DOCX while keeping the input stream open until conversion finishes, saving to StreamOpen.docx.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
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
        if (stream != null)
        {
            stream.Flush();
        }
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
            string inputPath = "input.epub";
            string outputPath = "StreamOpen.docx";

            using (Stream inputStream = File.OpenRead(inputPath))
            {
                using (var provider = new MemoryStreamProvider())
                {
                    var options = new DocSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertEPUB(inputStream, options, provider);

                    if (provider.Streams.Count > 0)
                    {
                        MemoryStream resultStream = provider.Streams[0];
                        resultStream.Position = 0;
                        using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                        {
                            resultStream.CopyTo(fileStream);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No output stream was generated.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}