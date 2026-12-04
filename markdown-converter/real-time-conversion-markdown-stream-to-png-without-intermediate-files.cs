// Perform real‑time conversion of a Markdown stream to PNG format without writing intermediate files.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.IO;

sealed class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, IDisposable
{
    public List<MemoryStream> Streams = new List<MemoryStream>();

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
        // No additional actions required for in-memory streams.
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
            // Sample markdown content
            string markdown = "# Sample Title\nThis is a **markdown** example converted to PNG.";
            byte[] markdownBytes = Encoding.UTF8.GetBytes(markdown);
            using (MemoryStream markdownStream = new MemoryStream(markdownBytes))
            {
                // Convert markdown stream to HTMLDocument
                HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Configure image save options for PNG
                ImageSaveOptions imgOptions = new ImageSaveOptions(ImageFormat.Png);

                // Create in-memory stream provider
                using (MemoryStreamProvider provider = new MemoryStreamProvider())
                {
                    // Convert HTML to PNG using the provider
                    Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, imgOptions, provider);

                    // Retrieve the generated PNG stream
                    if (provider.Streams.Count > 0)
                    {
                        MemoryStream pngStream = provider.Streams[0];
                        pngStream.Position = 0;

                        // Save the PNG to a file (final output)
                        using (FileStream file = File.Create("output.png"))
                        {
                            pngStream.CopyTo(file);
                        }

                        Console.WriteLine("Markdown has been converted to PNG and saved as 'output.png'.");
                    }
                    else
                    {
                        Console.WriteLine("No PNG stream was generated.");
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