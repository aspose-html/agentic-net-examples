// Convert an SVG file to DOCX via custom MemoryStreamProvider and write to docx_stream.bin.

using System;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
{
    private readonly System.Collections.Generic.List<System.IO.MemoryStream> _streams = new System.Collections.Generic.List<System.IO.MemoryStream>();
    public System.Collections.Generic.IReadOnlyList<System.IO.MemoryStream> Streams => _streams;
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
        for (int i = _streams.Count - 1; i >= 0; i--)
        {
            _streams[i].Dispose();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string svgPath = "sample.svg";
            if (!System.IO.File.Exists(svgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(svgPath, svgContent);
            }

            string outputPath = "docx_stream.bin";

            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            using (var provider = new MemoryStreamProvider())
            {
                var svgDocument = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
                Aspose.Html.Converters.Converter.ConvertSVG(svgDocument, options, provider);

                if (provider.Streams.Count > 0)
                {
                    var memory = provider.Streams[0];
                    memory.Position = 0;
                    using (var fileStream = new System.IO.FileStream(outputPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                    {
                        memory.CopyTo(fileStream);
                    }
                    System.Console.WriteLine($"DOCX content written to {outputPath} (size: {memory.Length} bytes).");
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