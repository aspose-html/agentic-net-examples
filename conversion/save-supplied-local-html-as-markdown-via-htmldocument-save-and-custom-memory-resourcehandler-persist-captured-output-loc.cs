// Save supplied local HTML as Markdown through HTMLDocument.Save and a custom memory ResourceHandler, then persist the captured output locally.

using System;
using System.IO;
using System.Collections.Generic;

class MemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        var ms = new MemoryStream();
        resource.Save(ms, context);
        ms.Position = 0;
        Streams.Add(ms);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "converted.md");

            // Load HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Convert to Markdown using a custom memory resource handler
                var handler = new MemoryResourceHandler();
                document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.Markdown);

                // Persist the captured Markdown output
                if (handler.Streams.Count > 0)
                {
                    using (FileStream fs = File.Create(outputPath))
                    {
                        handler.Streams[0].CopyTo(fs);
                    }
                }
            }

            Console.WriteLine("Conversion completed. Markdown saved at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}