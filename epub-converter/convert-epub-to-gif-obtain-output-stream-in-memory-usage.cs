// Convert EPUB to GIF and obtain the output stream via ICreateStreamProvider for in‑memory usage.

using System;

class MemoryStreamProvider : Aspose.Html.IO.ICreateStreamProvider, System.IDisposable
{
    private System.Collections.Generic.List<System.IO.MemoryStream> streams = new System.Collections.Generic.List<System.IO.MemoryStream>();

    public System.IO.Stream GetStream(string name, string extension)
    {
        var ms = new System.IO.MemoryStream();
        streams.Add(ms);
        return ms;
    }

    public System.IO.Stream GetStream(string name, string extension, int capacity)
    {
        var ms = new System.IO.MemoryStream(capacity);
        streams.Add(ms);
        return ms;
    }

    public void ReleaseStream(System.IO.Stream stream)
    {
        // No additional actions required for in-memory streams
    }

    public void Dispose()
    {
        foreach (var s in streams)
        {
            s.Dispose();
        }
    }

    public System.IO.Stream GetFirstStream()
    {
        return streams.Count > 0 ? streams[0] : null;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.gif";

            // Create a minimal placeholder EPUB file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllBytes(inputPath, new byte[0]);
            }

            using (System.IO.FileStream epubStream = System.IO.File.OpenRead(inputPath))
            {
                var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                var provider = new MemoryStreamProvider();

                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, options, provider);

                var gifStream = provider.GetFirstStream();
                if (gifStream != null)
                {
                    gifStream.Position = 0;
                    using (System.IO.FileStream file = System.IO.File.Create(outputPath))
                    {
                        gifStream.CopyTo(file);
                    }
                    System.Console.WriteLine($"EPUB converted to GIF and saved to '{outputPath}'.");
                }
                else
                {
                    System.Console.WriteLine("No GIF stream was generated.");
                }

                provider.Dispose();
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}