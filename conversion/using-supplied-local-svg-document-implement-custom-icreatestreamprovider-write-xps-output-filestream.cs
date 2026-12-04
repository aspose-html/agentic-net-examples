// Using a supplied local SVG document, implement a custom ICreateStreamProvider and use it to write XPS output to a FileStream.

using System;
using System.Collections.Generic;
using System.IO;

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
        return GetStream(name, extension);
    }

    public void ReleaseStream(Stream stream)
    {
        stream.Flush();
    }

    public void Dispose()
    {
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
            string baseUri = "about:blank";

            var options = new Aspose.Html.Saving.XpsSaveOptions();

            using (var provider = new MemoryStreamProvider())
            {
                Aspose.Html.Converters.Converter.ConvertSVG(svgContent, baseUri, options, provider);

                if (provider.Streams.Count > 0)
                {
                    var xpsStream = provider.Streams[0];
                    xpsStream.Position = 0;

                    using (var fileStream = new FileStream("output.xps", FileMode.Create, FileAccess.Write))
                    {
                        xpsStream.CopyTo(fileStream);
                    }

                    Console.WriteLine("XPS file saved to output.xps");
                }
                else
                {
                    Console.WriteLine("No XPS stream was generated.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}