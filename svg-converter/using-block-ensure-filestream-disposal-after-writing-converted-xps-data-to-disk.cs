// Use a using block to ensure FileStream disposal after writing converted XPS data to disk.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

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
        string htmlPath = "sample.html";
        string outputPath = "output.xps";

        try
        {
            // Ensure sample HTML file exists
            if (!File.Exists(htmlPath))
            {
                using (FileStream fs = new FileStream(htmlPath, FileMode.Create, FileAccess.Write))
                using (StreamWriter writer = new StreamWriter(fs))
                {
                    writer.Write("<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
                }
            }

            // Create custom stream provider
            using (MemoryStreamProvider provider = new MemoryStreamProvider())
            {
                // Set up XPS save options
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

                // Convert HTML to XPS using the provider
                Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, provider);

                // Get the first generated XPS stream
                MemoryStream xpsStream = provider.Streams[0];
                xpsStream.Position = 0;

                // Write the XPS data to disk using a using block for FileStream
                using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    xpsStream.CopyTo(fileStream);
                }
            }

            Console.WriteLine("Conversion completed successfully. XPS saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}