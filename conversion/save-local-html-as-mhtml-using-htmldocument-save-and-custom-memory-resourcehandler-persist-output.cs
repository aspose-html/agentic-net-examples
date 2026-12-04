// Save supplied local HTML as MHTML through HTMLDocument.Save and a custom memory ResourceHandler, then persist the captured output locally.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Saving.ResourceHandlers;

class MemoryResourceHandler : ResourceHandler
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();
    public IReadOnlyList<MemoryStream> Streams => _streams;

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        var memory = new MemoryStream();
        resource.OutputUrl = new Aspose.Html.Url("memory://" + _streams.Count);
        resource.Save(memory, context);
        memory.Position = 0;
        _streams.Add(memory);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            string outputPath = Path.Combine(outputDir, "result.mhtml");

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                var handler = new MemoryResourceHandler();
                document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.MHTML);

                if (handler.Streams.Count > 0)
                {
                    using (FileStream fs = File.Create(outputPath))
                    {
                        handler.Streams[0].CopyTo(fs);
                    }
                }
                else
                {
                    Console.WriteLine("No output captured by the resource handler.");
                }
            }

            Console.WriteLine("MHTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}