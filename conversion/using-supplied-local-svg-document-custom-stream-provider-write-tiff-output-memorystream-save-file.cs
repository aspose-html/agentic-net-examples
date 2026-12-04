// Using a supplied local SVG document, use a custom stream provider to write TIFF output to a MemoryStream and then save the file.

using System;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
{
    private readonly System.Collections.Generic.List<System.IO.MemoryStream> _streams = new System.Collections.Generic.List<System.IO.MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new System.IO.MemoryStream();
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
    }

    public System.Collections.Generic.IReadOnlyList<System.IO.MemoryStream> Streams => _streams;
}

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            if (!System.IO.File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            var imageOptions = new Aspose.Html.Saving.ImageSaveOptions();
            imageOptions.Format = Aspose.Html.Rendering.Image.ImageFormat.Tiff;

            using (var provider = new MemoryStreamProvider())
            {
                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, imageOptions, provider);

                if (provider.Streams.Count > 0)
                {
                    string outputPath = "output.tiff";
                    using (var fileStream = System.IO.File.Create(outputPath))
                    {
                        var memStream = provider.Streams[0];
                        memStream.Position = 0;
                        memStream.CopyTo(fileStream);
                    }
                    System.Console.WriteLine($"TIFF image saved to {outputPath}");
                }
                else
                {
                    System.Console.WriteLine("No output stream was generated.");
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}