// Save an HTMLDocument constructed from a supplied local markup stream as Markdown through a custom ResourceHandler and persist the captured output.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

class InMemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly List<MemoryStream> _streams = new List<MemoryStream>();
    public IReadOnlyList<MemoryStream> Streams => _streams;

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        var ms = new MemoryStream();
        resource.Save(ms, context);
        ms.Position = 0;
        _streams.Add(ms);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string htmlCode = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><p>This is a test.</p></body></html>";
            var htmlBytes = Encoding.UTF8.GetBytes(htmlCode);
            using var markupStream = new MemoryStream(htmlBytes);
            var document = new Aspose.Html.HTMLDocument(markupStream, "about:blank");

            var handler = new InMemoryResourceHandler();

            document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.Markdown);

            if (handler.Streams.Count > 0)
            {
                var markdownStream = handler.Streams[0];
                using var reader = new StreamReader(markdownStream, Encoding.UTF8);
                string markdown = reader.ReadToEnd();

                string outputPath = "output.md";
                File.WriteAllText(outputPath, markdown, Encoding.UTF8);
                Console.WriteLine("Markdown conversion completed. Saved at " + outputPath);
                Console.WriteLine("Markdown content:");
                Console.WriteLine(markdown);
            }
            else
            {
                Console.WriteLine("No markdown output captured.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}