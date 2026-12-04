// Using a supplied local SVG document, implement a custom ICreateStreamProvider and use it to write TIFF output to a MemoryStream.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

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
        for (int i = _streams.Count - 1; i >= 0; i--)
        {
            _streams[i].Dispose();
        }
    }

    public IReadOnlyList<MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal SVG file if it does not exist
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue""/>
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange""/>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Configure image save options for TIFF
            var options = new Aspose.Html.Saving.ImageSaveOptions();
            options.Format = Aspose.Html.Rendering.Image.ImageFormat.Tiff;

            // Use custom stream provider to capture output in memory
            using (var provider = new MemoryStreamProvider())
            {
                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, provider);

                // Access the generated TIFF stream(s)
                foreach (var ms in provider.Streams)
                {
                    ms.Position = 0; // rewind before reading
                    // For demonstration, write the TIFF to a file
                    string outputPath = "output.tiff";
                    using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                    {
                        ms.CopyTo(fileStream);
                    }
                    Console.WriteLine($"TIFF image saved to '{outputPath}'. Size: {ms.Length} bytes.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}