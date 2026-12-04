// Verify that the Converter object releases unmanaged resources by checking memory usage after multiple conversions.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Aspose.Html.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html;

class CustomStreamProvider : ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public Stream GetStream(string name, string extension)
    {
        var ms = new MemoryStream();
        Streams.Add(ms);
        return ms;
    }

    public Stream GetStream(string name, string extension, int page)
    {
        var ms = new MemoryStream();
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
        foreach (var s in Streams)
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
            // Prepare simple HTML content
            string htmlContent = "<html><body><h1>Test Document</h1></body></html>";
            byte[] htmlBytes = Encoding.UTF8.GetBytes(htmlContent);
            using (MemoryStream htmlStream = new MemoryStream(htmlBytes))
            {
                // Load HTMLDocument from stream (base URI is required)
                HTMLDocument document = new HTMLDocument(htmlStream, "about:blank");

                // PDF save options
                PdfSaveOptions options = new PdfSaveOptions();

                // Record initial memory usage
                long initialMemory = GC.GetTotalMemory(true);
                Console.WriteLine($"Initial memory: {initialMemory} bytes");

                int iterations = 10;
                for (int i = 0; i < iterations; i++)
                {
                    using (CustomStreamProvider provider = new CustomStreamProvider())
                    {
                        // Perform conversion
                        Aspose.Html.Converters.Converter.ConvertHTML(document, options, provider);

                        // Optionally, access the generated PDF stream (first page)
                        if (provider.Streams.Count > 0)
                        {
                            MemoryStream resultStream = provider.Streams[0];
                            resultStream.Position = 0;
                            // For demonstration, write to a temporary file (not required for memory test)
                            string tempPath = Path.Combine(Path.GetTempPath(), $"output_{i}.pdf");
                            using (FileStream fileStream = new FileStream(tempPath, FileMode.Create, FileAccess.Write))
                            {
                                resultStream.CopyTo(fileStream);
                            }
                        }
                    }

                    // Force garbage collection after each iteration
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }

                // Record final memory usage
                long finalMemory = GC.GetTotalMemory(true);
                Console.WriteLine($"Final memory: {finalMemory} bytes");
                Console.WriteLine($"Memory difference: {finalMemory - initialMemory} bytes");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}