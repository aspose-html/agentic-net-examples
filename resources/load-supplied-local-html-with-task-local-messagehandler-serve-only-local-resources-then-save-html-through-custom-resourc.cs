// Load supplied local HTML with a task-local MessageHandler that serves only supplied local resources, then save HTML through a custom ResourceHandler.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Services;

public sealed class LocalOnlyMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        string requestUri = context.Request.RequestUri == null ? string.Empty : context.Request.RequestUri.ToString();
        if (!string.IsNullOrEmpty(requestUri) && !requestUri.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Only local file resources are allowed.");
        }
        Next(context);
    }
}

public class CustomResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputFolder;

    public CustomResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
        Directory.CreateDirectory(_outputFolder);
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Determine a file name for the resource
        string fileName = Path.GetFileName(resource.OriginalReference);
        if (string.IsNullOrEmpty(fileName))
        {
            fileName = Guid.NewGuid().ToString() + ".bin";
        }

        string outputPath = Path.Combine(_outputFolder, fileName);

        // Set the output URL for the resource
        resource.OutputUrl = new Aspose.Html.Url(outputPath);

        // Save the resource content to the file
        using (FileStream fs = File.OpenWrite(outputPath))
        {
            resource.Save(fs, context);
        }
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);
            string htmlFilePath = Path.Combine(dataDir, "sample.html");
            if (!File.Exists(htmlFilePath))
            {
                File.WriteAllText(htmlFilePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src=\"image.png\" alt=\"Sample Image\"/></body></html>");
                // Create a dummy local image resource
                string imagePath = Path.Combine(dataDir, "image.png");
                using (var bmp = new System.Drawing.Bitmap(100, 100))
                {
                    using (var g = System.Drawing.Graphics.FromImage(bmp))
                    {
                        g.Clear(System.Drawing.Color.AliceBlue);
                    }
                    bmp.Save(imagePath, System.Drawing.Imaging.ImageFormat.Png);
                }
            }

            // Configure Aspose.Html with the custom message handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            Aspose.Html.Net.MessageHandlerCollection handlers = networkService.MessageHandlers;
            handlers.Insert(0, new LocalOnlyMessageHandler());

            // Load the HTML document using the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlFilePath, configuration);

            // Prepare custom resource handler
            string resourcesOutputFolder = Path.Combine(Directory.GetCurrentDirectory(), "SavedResources");
            CustomResourceHandler resourceHandler = new CustomResourceHandler(resourcesOutputFolder);

            // Set save options (e.g., max handling depth)
            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            saveOptions.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Save the document using the custom resource handler
            document.Save(resourceHandler, saveOptions);

            // Additionally, save the main HTML file to an output location
            string outputHtmlPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputHtmlPath);

            Console.WriteLine("HTML document and its resources have been saved successfully.");
            Console.WriteLine($"Main HTML: {outputHtmlPath}");
            Console.WriteLine($"Resources folder: {resourcesOutputFolder}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}