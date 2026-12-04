// Load an SVG file and convert to XPS using a custom ICreateStreamProvider that writes to a FileStream.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class FileStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    private readonly string _outputDirectory;
    private readonly List<Stream> _resources = new List<Stream>();

    public FileStreamProvider(string outputDirectory)
    {
        _outputDirectory = outputDirectory;
    }

    public Stream GetStream(string name, string extension)
    {
        string filePath = Path.Combine(_outputDirectory, $"{name}.{extension}");
        Stream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        _resources.Add(stream);
        return stream;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        string filePath = Path.Combine(_outputDirectory, $"{name}_{page}.{extension}");
        Stream stream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        _resources.Add(stream);
        return stream;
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
    static void Main(string[] args)
    {
        try
        {
            string inputSvgPath = "sample.svg";
            if (!File.Exists(inputSvgPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                File.WriteAllText(inputSvgPath, svgContent);
            }

            string outputDirectory = "output";
            Directory.CreateDirectory(outputDirectory);

            using (FileStreamProvider provider = new FileStreamProvider(outputDirectory))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                Aspose.Html.Converters.Converter.ConvertSVG(inputSvgPath, options, provider);
            }

            Console.WriteLine("SVG to XPS conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}