// Use a FileStream to write the XPS output directly to a network share with appropriate permissions.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.IO;

class MemoryStreamProvider : ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string contentType)
    {
        MemoryStream ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string contentType, int bufferSize)
    {
        MemoryStream msPage = new MemoryStream();
        Streams.Add(msPage);
        return msPage;
    }

    public void ReleaseStream(Stream stream)
    {
        if (stream != null)
        {
            stream.Position = 0;
        }
    }

    public void Dispose()
    {
        foreach (MemoryStream s in Streams)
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
            // Prepare a minimal HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Set XPS save options
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            // Use a stream provider to capture the XPS output in memory
            MemoryStreamProvider provider = new MemoryStreamProvider();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, provider);

            // Retrieve the generated XPS stream
            MemoryStream xpsStream = provider.Streams[0];
            xpsStream.Position = 0;

            // Define the network share path (replace with a valid UNC path)
            string networkPath = @"\\localhost\SharedFolder\output.xps";

            // Write the XPS stream directly to the network share using FileStream
            using (FileStream fileStream = new FileStream(networkPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                xpsStream.CopyTo(fileStream);
            }

            Console.WriteLine("XPS file has been saved to the network share successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}