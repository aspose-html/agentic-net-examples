// Provide a CLI option to limit the maximum number of resources extracted per page.

using System;
using System.IO;
using System.Collections.Generic;

class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler
{
    public List<Aspose.Html.Saving.Resource> Resources = new List<Aspose.Html.Saving.Resource>();

    public MyResourceHandler(string directory) : base(directory) { }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        Resources.Add(resource);
        base.HandleResource(resource, context);
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Default values
            int maxDepth = 5;
            string inputHtmlPath = "input.html";
            string outputHtmlPath = "output.html";
            string resourceDirectory = "resources";

            // Parse CLI option --maxDepth <value>
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i].Equals("--maxDepth", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
                {
                    if (int.TryParse(args[i + 1], out int parsed))
                    {
                        maxDepth = parsed;
                    }
                    i++; // skip value
                }
            }

            // Ensure input HTML exists (create minimal sample if needed)
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Ensure resource directory exists
            if (!Directory.Exists(resourceDirectory))
            {
                Directory.CreateDirectory(resourceDirectory);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Create custom resource handler
            MyResourceHandler resourceHandler = new MyResourceHandler(resourceDirectory);

            // Configure save options with max handling depth
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = maxDepth;

            // Save document with resources extracted
            document.Save(resourceHandler, options);
            // Also save the main HTML file
            document.Save(outputHtmlPath);

            Console.WriteLine($"HTML saved to '{outputHtmlPath}'.");
            Console.WriteLine($"Resources saved to '{resourceDirectory}'.");
            Console.WriteLine($"Maximum handling depth set to {maxDepth}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}