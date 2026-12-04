// Load an SVG file and convert to TIFF using default settings and a custom FileStream provider.

using System;
using System.IO;
using System.Collections.Generic;
using System.Net.Sockets;
using Aspose.Html.IO;

class CustomStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly string _host;
    private readonly int _port;
    private readonly List<IDisposable> _resources = new List<IDisposable>();

    public CustomStreamProvider(string host, int port)
    {
        _host = host;
        _port = port;
    }

    public Stream GetStream(string name, string extension)
    {
        TcpClient client = new TcpClient(_host, _port);
        _resources.Add(client);
        Stream stream = client.GetStream();
        _resources.Add(stream);
        return stream;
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
        for (int i = _resources.Count - 1; i >= 0; i--)
        {
            _resources[i].Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string svgPath = "sample.svg";
            string tiffPathDefault = "output_default.tiff";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string minimalSvg = "<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'><rect width='100' height='100' fill='red'/></svg>";
                File.WriteAllText(svgPath, minimalSvg);
            }

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);

            // Convert SVG to TIFF using default settings
            Aspose.Html.Saving.ImageSaveOptions defaultOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            Aspose.Html.Converters.Converter.ConvertSVG(document, defaultOptions, tiffPathDefault);
            Console.WriteLine("Default conversion completed: " + tiffPathDefault);

            // Convert SVG to TIFF using a custom stream provider
            string svgContent = File.ReadAllText(svgPath);
            string baseUri = "file:///" + Path.GetFullPath(svgPath).Replace("\\", "/");
            Aspose.Html.Saving.ImageSaveOptions providerOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);

            using (CustomStreamProvider provider = new CustomStreamProvider("localhost", 12345))
            {
                Aspose.Html.Converters.Converter.ConvertSVG(svgContent, baseUri, providerOptions, provider);
                Console.WriteLine("Conversion with custom stream provider completed.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}