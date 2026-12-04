// While saving supplied local HTML, create a custom ResourceHandler that saves each resource using UTF-8 encoded filenames.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = "input.html";
            string outputPath = "output.html";
            string resourceDirectory = "resources";
            string csvPath = "resources.csv";

            // Ensure resource directory exists
            Directory.CreateDirectory(resourceDirectory);

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Hello World</h1>
    <img src=""https://example.com/image.png"" alt=""Sample Image"" />
</body>
</html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Create custom resource handler
            CustomResourceHandler resourceHandler = new CustomResourceHandler(resourceDirectory);

            // Save the document using the custom handler
            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(resourceHandler, saveOptions);

            // Copy the main HTML file to the desired output location
            File.Copy(sourcePath, outputPath, true);

            // Write resource information to CSV
            using (StreamWriter csvWriter = new StreamWriter(csvPath, false))
            {
                csvWriter.WriteLine("Type,URL,LocalPath");
                foreach (Aspose.Html.Saving.Resource resource in resourceHandler.Resources)
                {
                    string type = resource.MimeType != null ? resource.MimeType.Type + "/" + resource.MimeType.SubType : "unknown";
                    string url = resource.OriginalUrl != null ? resource.OriginalUrl.Href : string.Empty;
                    string localPath = resource.OutputUrl != null ? resource.OutputUrl.Href : string.Empty;
                    csvWriter.WriteLine($"{type},{url},{localPath}");
                }
            }

            Console.WriteLine("HTML saved to: " + outputPath);
            Console.WriteLine("Resources saved to directory: " + resourceDirectory);
            Console.WriteLine("Resource list written to: " + csvPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Custom resource handler that encodes filenames using UTF-8 percent-encoding
class CustomResourceHandler : Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler
{
    public List<Aspose.Html.Saving.Resource> Resources = new List<Aspose.Html.Saving.Resource>();
    private readonly string _directory;

    public CustomResourceHandler(string directory) : base(directory)
    {
        _directory = directory;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Get original filename
        string originalName = Path.GetFileName(resource.OriginalUrl != null ? resource.OriginalUrl.Href : "resource");
        // Encode filename using UTF-8 percent-encoding
        string encodedName = Uri.EscapeDataString(originalName);
        // Set the output URL to the encoded filename within the resource directory
        string outputPath = Path.Combine(_directory, encodedName);
        resource.OutputUrl = new Aspose.Html.Url(outputPath);
        Resources.Add(resource);
        base.HandleResource(resource, context);
    }
}