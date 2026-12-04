// Convert an EPUB stream to XPS using Converter.ConvertEPUB with XpsSaveOptions and ICreateStreamProvider.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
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
        string inputPath = "sample.epub";
        string outputPath = "output.xps";

        try
        {
            using (Stream inputStream = File.OpenRead(inputPath))
            {
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    XpsSaveOptions options = new XpsSaveOptions();

                    Aspose.Html.Converters.Converter.ConvertEPUB(inputStream, options, provider);

                    if (provider.Streams.Count > 0)
                    {
                        MemoryStream resultStream = provider.Streams[0];
                        resultStream.Position = 0;
                        using (FileStream outputFile = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                        {
                            resultStream.CopyTo(outputFile);
                        }
                        Console.WriteLine("Conversion succeeded. XPS saved to: " + outputPath);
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
            Console.WriteLine("Error during EPUB to XPS conversion: " + ex.Message);
        }
    }
}