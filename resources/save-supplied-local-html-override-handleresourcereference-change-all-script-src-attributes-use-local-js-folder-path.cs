// While saving supplied local HTML, override HandleResourceReference to change all script src attributes to use a local "js" folder path.

using System;
using System.IO;

class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _inputPath;
    private readonly string _outputPath;

    public MyResourceHandler(string inputPath, string outputPath)
    {
        _inputPath = inputPath;
        _outputPath = outputPath;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // No custom processing needed for the resource content.
    }

    public override string HandleResourceReference(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Redirect the main HTML document to the desired output path.
        if (string.Equals(resource.OriginalReference, _inputPath, StringComparison.OrdinalIgnoreCase))
        {
            return _outputPath;
        }

        // For script resources, rewrite the reference to the local "js" folder.
        string extension = Path.GetExtension(resource.OriginalReference);
        if (!string.IsNullOrEmpty(extension) && extension.Equals(".js", StringComparison.OrdinalIgnoreCase))
        {
            string fileName = Path.GetFileName(resource.OriginalReference);
            return "js/" + fileName;
        }

        // Default handling for all other resources.
        return base.HandleResourceReference(resource, context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist.
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><head><script src=\"script.js\"></script></head><body>Hello World</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document.
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create the custom resource handler.
            MyResourceHandler handler = new MyResourceHandler(inputPath, outputPath);

            // Save the document using the handler, which rewrites script src attributes.
            document.Save(handler);
            
            Console.WriteLine("Document saved successfully to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}