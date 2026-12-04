// Save an HTML document using custom MemoryResourceHandler, then write each captured resource stream to separate files on disk.

using System;
using System.IO;
using System.Collections.Generic;

public class MemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler, IDisposable
{
    public List<(string FileName, MemoryStream Stream)> Resources { get; } = new List<(string, MemoryStream)>();

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Determine a file name for the resource
        string fileName = Path.GetFileName(resource.OriginalUrl.Pathname);
        if (string.IsNullOrEmpty(fileName))
        {
            string extension = resource.MimeType?.SubType != null ? "." + resource.MimeType.SubType : "";
            fileName = $"resource_{Resources.Count}{extension}";
        }

        // Set a dummy output URL to satisfy the Save call
        resource.OutputUrl = new Aspose.Html.Url("memory:" + fileName);

        // Capture the resource data into a memory stream
        var ms = new MemoryStream();
        resource.Save(ms, context);
        ms.Position = 0;
        Resources.Add((fileName, ms));
    }

    public void Dispose()
    {
        foreach (var item in Resources)
        {
            item.Stream.Dispose();
        }
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output_resources");
            Directory.CreateDirectory(outputDir);

            // Sample HTML containing an external image
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1><img src=\"https://example.com/image.png\" /></body></html>";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Save the document while capturing its resources in memory
                using (MemoryResourceHandler handler = new MemoryResourceHandler())
                {
                    document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.Original);

                    // Write the main HTML file
                    string htmlPath = Path.Combine(outputDir, "document.html");
                    document.Save(htmlPath, Aspose.Html.Saving.HTMLSaveFormat.Original);

                    // Write each captured resource to a separate file
                    int index = 0;
                    foreach (var res in handler.Resources)
                    {
                        string fileName = string.IsNullOrEmpty(res.FileName) ? $"resource_{index}" : res.FileName;
                        string filePath = Path.Combine(outputDir, fileName);
                        using (FileStream fs = File.Create(filePath))
                        {
                            res.Stream.CopyTo(fs);
                        }
                        index++;
                    }
                }
            }

            Console.WriteLine("HTML document and resources have been saved to: " + outputDir);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}