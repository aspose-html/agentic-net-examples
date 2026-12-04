// While saving supplied local HTML, use custom MemoryResourceHandler to capture resources, then write each resource to a file named with a generated unique identifier.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output");
            System.IO.Directory.CreateDirectory(outputDir);

            // Prepare sample HTML file
            string inputHtmlPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "sample.html");
            if (!System.IO.File.Exists(inputHtmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src=\"https://example.com/image.png\" alt=\"Sample Image\"/></body></html>";
                System.IO.File.WriteAllText(inputHtmlPath, htmlContent);
            }

            // Load HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath, "about:blank"))
            {
                // Capture resources in memory
                var handler = new MemoryResourceHandler();
                var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                document.Save(handler, saveOptions);

                // Write each captured resource to a uniquely named file
                foreach (var stream in handler.Streams)
                {
                    stream.Position = 0;
                    string uniqueFileName = System.Guid.NewGuid().ToString() + ".bin";
                    string outputPath = System.IO.Path.Combine(outputDir, uniqueFileName);
                    using (System.IO.FileStream fs = System.IO.File.Create(outputPath))
                    {
                        stream.CopyTo(fs);
                    }
                }
            }

            System.Console.WriteLine("Resources have been saved to: " + outputDir);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Custom resource handler that stores each resource in a MemoryStream
public sealed class MemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    public System.Collections.Generic.List<System.IO.MemoryStream> Streams { get; } = new System.Collections.Generic.List<System.IO.MemoryStream>();

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        var memoryStream = new System.IO.MemoryStream();
        // Assign a dummy output URL (required before saving)
        resource.OutputUrl = new Aspose.Html.Url("memory:" + System.Guid.NewGuid().ToString());
        resource.Save(memoryStream, context);
        Streams.Add(memoryStream);
    }
}