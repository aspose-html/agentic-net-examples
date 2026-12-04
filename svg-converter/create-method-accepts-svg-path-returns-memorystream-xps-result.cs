// Create a method that accepts an SVG path and returns a MemoryStream containing the XPS result.

using System;
using System.IO;
using System.Collections.Generic;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        _streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int page)
    {
        return GetStream(name, extension);
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        stream.Flush();
    }

    public void Dispose()
    {
        foreach (var ms in _streams)
        {
            ms.Dispose();
        }
        _streams.Clear();
    }

    public IReadOnlyList<MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal SVG file
            string svgPath = "sample.svg";
            string svgContent = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
            File.WriteAllText(svgPath, svgContent);

            // Convert SVG to XPS in memory
            using (MemoryStream xpsStream = ConvertSvgToXps(svgPath))
            {
                // Save the XPS stream to a file for verification
                string outputPath = "output.xps";
                using (FileStream file = File.Create(outputPath))
                {
                    xpsStream.CopyTo(file);
                }
                Console.WriteLine($"XPS file saved to: {Path.GetFullPath(outputPath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static MemoryStream ConvertSvgToXps(string svgPath)
    {
        // Provider to capture the XPS output in memory
        var provider = new MemoryStreamProvider();

        // XPS save options
        var options = new Aspose.Html.Saving.XpsSaveOptions();

        // Base URI (required by the API)
        string baseUri = "about:blank";

        // Perform conversion
        Aspose.Html.Converters.Converter.ConvertSVG(svgPath, baseUri, options, provider);

        // Retrieve the generated XPS stream
        MemoryStream xpsStream = provider.Streams[0];
        xpsStream.Position = 0;
        return xpsStream;
    }
}