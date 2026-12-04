// Convert an MHTML stream to DOCX using Converter.ConvertMHTML with DocSaveOptions and ICreateStreamProvider.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

public class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();
    public IReadOnlyList<MemoryStream> Streams => _streams;

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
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
        foreach (var ms in _streams)
        {
            ms.Dispose();
        }
        _streams.Clear();
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.docx";

            if (!File.Exists(inputPath))
            {
                string mhtmlContent = "From: <test@example.com>\nSubject: Test\n\n<html><body><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            using (Stream inputStream = File.OpenRead(inputPath))
            {
                var saveOptions = new Aspose.Html.Saving.DocSaveOptions();
                using (var provider = new MemoryStreamProvider())
                {
                    Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, saveOptions, provider);

                    if (provider.Streams.Count > 0)
                    {
                        var memory = provider.Streams[0];
                        memory.Seek(0, SeekOrigin.Begin);
                        using (FileStream fs = File.Create(outputPath))
                        {
                            memory.CopyTo(fs);
                        }
                        Console.WriteLine("Conversion completed. Output saved to " + outputPath);
                    }
                    else
                    {
                        Console.WriteLine("No output streams were generated.");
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