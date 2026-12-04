// Develop a utility that reads MHTML from a network stream and saves XPS to a temporary folder.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.Html.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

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
            // Simulate reading MHTML from a network stream
            string mhtmlContent = "<html><body>Sample MHTML content</body></html>";
            byte[] mhtmlBytes = Encoding.UTF8.GetBytes(mhtmlContent);
            using (MemoryStream mhtmlStream = new MemoryStream(mhtmlBytes))
            {
                // Prepare XPS save options
                XpsSaveOptions options = new XpsSaveOptions();

                // Create custom stream provider to capture output
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert MHTML to XPS using the provider
                    Aspose.Html.Converters.Converter.ConvertMHTML(mhtmlStream, options, provider);

                    // Retrieve the first generated XPS stream
                    if (provider.Streams.Count > 0)
                    {
                        MemoryStream xpsStream = provider.Streams[0];
                        xpsStream.Position = 0;

                        // Define output path in temporary folder
                        string outputPath = Path.Combine(Path.GetTempPath(), "output.xps");

                        // Write the XPS stream to file
                        using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                        {
                            xpsStream.CopyTo(fileStream);
                        }

                        Console.WriteLine("XPS file saved to: " + outputPath);
                    }
                    else
                    {
                        Console.WriteLine("No XPS stream was generated.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}