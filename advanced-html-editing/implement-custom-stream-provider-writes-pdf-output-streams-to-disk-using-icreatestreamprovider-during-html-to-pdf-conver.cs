// Implement a custom stream provider that writes PDF output streams to disk using ICreateStreamProvider during HTML to PDF conversion.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html;

class DiskStreamProvider : ICreateStreamProvider, IDisposable
{
    private readonly string _outputDirectory;
    private readonly List<Stream> _streams = new List<Stream>();

    public DiskStreamProvider(string outputDirectory)
    {
        _outputDirectory = outputDirectory;
        if (!Directory.Exists(_outputDirectory))
        {
            Directory.CreateDirectory(_outputDirectory);
        }
    }

    public Stream GetStream(string name, string extension)
    {
        string filePath = Path.Combine(_outputDirectory, $"{name}.{extension}");
        var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        _streams.Add(fileStream);
        return fileStream;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        string filePath = Path.Combine(_outputDirectory, $"{name}_{page}.{extension}");
        var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        _streams.Add(fileStream);
        return fileStream;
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
        foreach (var s in _streams)
        {
            s.Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputDirectory = "output";

            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Load HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Set PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            // Create custom provider that writes streams to disk
            using (var provider = new DiskStreamProvider(outputDirectory))
            {
                // Convert HTML to PDF using the provider
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);
            }

            Console.WriteLine("HTML successfully converted to PDF. Files are saved in the '" + outputDirectory + "' directory.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}