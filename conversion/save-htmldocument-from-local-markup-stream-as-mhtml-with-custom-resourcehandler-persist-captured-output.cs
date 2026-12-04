// Save an HTMLDocument constructed from a supplied local markup stream as MHTML through a custom ResourceHandler and persist the captured output.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    public List<MemoryStream> Streams = new List<MemoryStream>();

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Capture the resource content into a memory stream
        MemoryStream ms = new MemoryStream();
        resource.Save(ms, context);
        ms.Position = 0;
        Streams.Add(ms);

        // Assign a dummy output URL to satisfy the API requirements
        resource.OutputUrl = new Aspose.Html.Url("about:blank");
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "result.mhtml";

            // Ensure a minimal sample HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Open the local markup stream
            using (Stream inputStream = File.OpenRead(inputPath))
            {
                // Construct HTMLDocument from the stream (base URI is a placeholder)
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputStream, "about:blank");

                // Create custom resource handler
                MyResourceHandler handler = new MyResourceHandler();

                // Save the document as MHTML using the custom handler
                document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.MHTML);

                // Persist the captured MHTML output (first captured stream corresponds to the main document)
                if (handler.Streams.Count > 0)
                {
                    using (FileStream fs = File.Create(outputPath))
                    {
                        handler.Streams[0].CopyTo(fs);
                    }
                    Console.WriteLine($"MHTML file saved to: {outputPath}");
                }
                else
                {
                    Console.WriteLine("No output captured by the resource handler.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}