// While saving supplied local HTML, override HandleResourceReference to change script src attributes to a local "js" directory path.

using System;
using System.IO;

class ScriptPathHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // No custom processing needed; default handling will save the resource.
    }

    public override string HandleResourceReference(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string original = resource.OriginalReference;
        if (!string.IsNullOrEmpty(original) && original.EndsWith(".js", StringComparison.OrdinalIgnoreCase))
        {
            return "js/" + Path.GetFileName(original);
        }
        return original;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist.
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><script src=\"script1.js\"></script></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document.
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure save options.
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Use custom resource handler to rewrite script src attributes.
            var handler = new ScriptPathHandler();

            // Save the document (the document is saved to its original location).
            document.Save(handler, options);

            // Copy the saved file to the desired output path.
            File.Copy(inputPath, outputPath, true);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}